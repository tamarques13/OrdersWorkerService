using OrdersWorkerService.src.Infrastructure.Interfaces;
using OrdersWorkerService.src.Infrastructure.RabbitMQ;

namespace OrdersWorkerService.src.Infrastructure.Hosting
{
    public class BackgroundWorker(IRabbitMQConnectionManager rabbitMQConnectionManager) : BackgroundService
    {
        private readonly IRabbitMQConnectionManager _rabbitMQConnectionManager = rabbitMQConnectionManager;

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await _rabbitMQConnectionManager.DisposeAsync();
                await _rabbitMQConnectionManager.CreateChannelAsync(cancellationToken);
                await _rabbitMQConnectionManager.CreateConsumerAsync(cancellationToken);
                await _rabbitMQConnectionManager.StartConnectionAsync(cancellationToken);

                await Task.Delay(Timeout.Infinite, cancellationToken);
            }
        }
    }
}