using OrdersWorkerService.Application.Interfaces;

namespace OrdersWorkerService.Infrastructure.Interfaces
{
    public interface IRabbitMQConnectionManager
    {
        Task CreateConnection();
        Task CreateChannelAsync(string queueName, CancellationToken cancellationToken);
        Task CreateConsumerAsync<TMessage>(string queueName, IMessageHandlerService<TMessage> handler, CancellationToken cancellationToken);
        Task StartConnectionAsync(string queueName, CancellationToken cancellationToken);
        ValueTask DisposeAsync();
    }
}