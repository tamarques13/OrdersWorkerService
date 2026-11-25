using OrdersWorkerService.src.Application.DTOs;
using OrdersWorkerService.src.Application.Interfaces;
using OrdersWorkerService.src.Infrastructure.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace OrdersWorkerService.src.Infrastructure.RabbitMQ
{
    public class RabbitMQConnectionManager(
        IConfiguration configuration, 
        ILogger<RabbitMQConnectionManager> logger,
        IOrderValidationService orderValidationService,
        IServiceScopeFactory serviceScopeFactory)
        : IRabbitMQConnectionManager, IAsyncDisposable
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger<RabbitMQConnectionManager> _logger = logger;
        private readonly IOrderValidationService _orderValidationService = orderValidationService;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

        private string? QueueName;
        private AsyncEventingBasicConsumer? Consumer;
        private IConnection? Connection;
        private IChannel? Channel;

        public async Task CreateChannelAsync(CancellationToken cancellationToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:Host"]!,
                Port = _configuration.GetValue<int>("RabbitMQ:Port"),
                UserName = _configuration["RabbitMQ:Username"]!,
                Password = _configuration["RabbitMQ:Password"]!,
                AutomaticRecoveryEnabled = true
            };
            
            Connection = await factory.CreateConnectionAsync(cancellationToken);
            Channel = await Connection.CreateChannelAsync(cancellationToken: cancellationToken);

            QueueName = _configuration["RabbitMQ:Queue"]!;

            await Channel.QueueDeclareAsync(QueueName, durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: cancellationToken);
            await Channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken);
        }

        public Task CreateConsumerAsync(CancellationToken cancellationToken)
        {
            var channel = Channel ?? throw new InvalidOperationException("RabbitMQ channel has not been initialized.");
            
            try
            {
                Consumer = new AsyncEventingBasicConsumer(channel);

                Consumer.ReceivedAsync += async (sender, args) =>
                {
                    try
                    {
                        var body = args.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);
                        var order = JsonSerializer.Deserialize<OrderMessageDto>
                            (
                                message, 
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                            );

                        if (order == null)
                        {
                            _logger.LogWarning("Message does not contain a valid order.");

                            await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                        }
                        else
                        {
                            var errors = _orderValidationService.ValidateOrder(order);

                            if (errors.Count > 0)
                            {
                                _logger.LogWarning("\n Order invalid:\n - {Errors}", string.Join("\n - ", errors));

                                await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                            }
                            else
                            {
                                _logger.LogInformation("Order validated successfully.");

                                await using var scope = _serviceScopeFactory.CreateAsyncScope();

                                var orderProcessService = scope.ServiceProvider.GetRequiredService<IOrderProcessService>();

                                try
                                    {
                                    await orderProcessService.ProcessAsync(order, cancellationToken);

                                    await channel.BasicAckAsync(args.DeliveryTag, multiple: false);
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError(ex, "Failed to process message {MessageId}.", message);

                                    // This type of error, consider a requeue with retry mechanism
                                    // Investigate Dead Letter Queue

                                    await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                                }
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        // This type of error, consider a requeue with retry mechanism
                        // Investigate Dead Letter Queue

                        _logger.LogWarning("Could not deserialize the message.");

                        await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                    }
                    catch (Exception ex)
                    {
                        // This type of error, consider a requeue with retry mechanism
                        // Investigate Dead Letter Queue

                        _logger.LogError(ex, "Error when consuming the message.");

                        await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating queue messages consumer.");
            }

            // Does not contain any asynchronous operations,
            // so we can return a completed task

            return Task.CompletedTask;
        }

        public async Task StartConnectionAsync(CancellationToken cancellationToken)
        {
            // Created this local variables to ensure correct erros are thrown if values don't exist

            var channel = Channel ?? throw new InvalidOperationException("RabbitMQ channel has not been initialized.");

            var consumer = Consumer ?? throw new InvalidOperationException("RabbitMQ consumer has not been initialized.");

            var queueName = QueueName;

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

        // Since RabbitMQConnection is Singleton, we need to implement
        // IAsyncDisposable to ensure that the connection and channel
        // are properly disposed of when the application shuts down.

        // This is to ensure that IConnection and IChannel closes external resourses
        // Such as TCP Sockets (two-way communication link between two programs)
        // and RabbitMQ registered resources (Active message listeners (consumers) and Temporary queues)

        public async ValueTask DisposeAsync()
        {
            if (Channel is not null)
            {
                await Channel.DisposeAsync();
                Channel = null;
            }

            if (Connection is not null)
            {
                await Connection.DisposeAsync();
                Connection = null;
            }
        }
    }
}
