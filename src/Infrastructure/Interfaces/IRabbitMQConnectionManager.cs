namespace OrdersWorkerService.src.Infrastructure.Interfaces
{
    public interface IRabbitMQConnectionManager
    {
        Task CreateChannelAsync(CancellationToken cancellationToken);
        Task CreateConsumerAsync(CancellationToken cancellationToken);
        Task StartConnectionAsync(CancellationToken cancellationToken);
        ValueTask DisposeAsync();
    }
}