using OrdersWorkerService.Application.Interfaces;
using OrdersWorkerService.Infrastructure.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;

namespace OrdersWorkerService.Infrastructure.RabbitMQ
{
    public class RabbitMQConnectionManager(IConfiguration configuration, ILogger<RabbitMQConnectionManager> logger) : IRabbitMQConnectionManager, IAsyncDisposable
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<RabbitMQConnectionManager> _logger = logger;

        private IConnection? Connection;
        private readonly ConcurrentDictionary<string, IChannel> _channels = new();
        private readonly ConcurrentDictionary<string, AsyncEventingBasicConsumer> _consumers = new();

        public async Task CreateConnection()
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:Host"]!,
                Port = _configuration.GetValue<int>("RabbitMQ:Port"),
                UserName = _configuration["RabbitMQ:Username"]!,
                Password = _configuration["RabbitMQ:Password"]!,
                AutomaticRecoveryEnabled = true
            };

            try
            {
                Connection = await factory.CreateConnectionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating RabbitMQ connection.");
            }
        }

        public async Task CreateChannelAsync(string queueName, CancellationToken cancellationToken)
        {
            try
            {
                var connection = Connection ?? throw new InvalidOperationException("RabbitMQ connection has not been initialized.");

                var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

                await channel.QueueDeclareAsync(queueName, durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: cancellationToken);
                await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken);

                _channels[queueName] = channel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating queue channel.");
            }   
        }

        public Task CreateConsumerAsync<TMessage>(string queueName, IMessageHandlerService<TMessage> handler, CancellationToken cancellationToken)
        {
            var channel = _channels.GetValueOrDefault(queueName) ?? throw new InvalidOperationException("RabbitMQ channel has not been initialized.");
            
            try
            {
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (sender, args) =>
                {
                    await HandleMessageAsync(args, channel, handler, cancellationToken);
                };

                _consumers[queueName] = consumer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating queue messages consumer.");
            }

            return Task.CompletedTask;
        }

        public async Task StartConnectionAsync(string queueName, CancellationToken cancellationToken)
        {
            var channel = _channels[queueName] ?? throw new InvalidOperationException("RabbitMQ channel has not been initialized.");

            var consumer = _consumers[queueName] ?? throw new InvalidOperationException("RabbitMQ consumer has not been initialized.");

            if (string.IsNullOrWhiteSpace(queueName))
            {
                throw new InvalidOperationException("RabbitMQ queue name has not been configured.");
            }
            
            try
            {
                await channel.BasicConsumeAsync(queueName, autoAck: false, consumer, cancellationToken);

                _logger.LogInformation("Background Worker has started consuming queue messages: {Queue}", queueName);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while consuming queue messages: {queueName}", ex);
            }
        }

        // ============================================================
        //
        // Note:
        // Since RabbitMQConnection is Singleton, we need to implement
        // IAsyncDisposable to ensure that the connection and channel
        // are properly disposed of when the application shuts down.
        //
        // This is to ensure that IConnection and IChannel closes external resourses
        // Such as TCP Sockets (two-way communication link between two programs)
        // and RabbitMQ registered resources (Active message listeners (consumers) and Temporary queues)
        //
        // ============================================================

        public async ValueTask DisposeAsync()
        {
            foreach (var channel in _channels.Values)
            {
                await channel.DisposeAsync();
            }

            _channels.Clear();

            if (Connection is not null)
            {
                await Connection.DisposeAsync();
                Connection = null;
            }
        }

        private async Task HandleMessageAsync<TMessage>(BasicDeliverEventArgs args, IChannel channel, IMessageHandlerService<TMessage> handler, CancellationToken cancellationToken)
        {
            var body = args.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var payload = JsonSerializer.Deserialize<TMessage>( message, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            try
            {
                if (payload == null)
                {
                    _logger.LogWarning("Message does not contain a valid payload.");
                    _logger.LogWarning("E.g. Added to dead letter queue");

                    await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                    return;
                }

                await handler.HandleAsync(payload, cancellationToken);
                await channel.BasicAckAsync(args.DeliveryTag, multiple: false);

            }
            catch (JsonException)
            {
                _logger.LogWarning("Could not deserialize the message.");
                _logger.LogWarning("E.g. Added to dead letter queue");

                await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error when consuming the message.");
                _logger.LogWarning("E.g. Added to dead letter queue");

                await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
            }
        }
    }
}
