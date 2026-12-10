using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;
using OrdersWorkerService.Infrastructure.Interfaces;

namespace OrdersWorkerService.Infrastructure.Hosting
{
    public class BackgroundWorker(
        IRabbitMQConnectionManager rabbitMQConnectionManager,
        IMessageHandlerService<OrderMessageDto> orderHandler)
        : IHostedService
    {
        private readonly IRabbitMQConnectionManager _rabbitMQConnectionManager = rabbitMQConnectionManager;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _rabbitMQConnectionManager.CreateConnection();
            await _rabbitMQConnectionManager.CreateChannelAsync("Orders", cancellationToken);
            await _rabbitMQConnectionManager.CreateConsumerAsync("Orders", orderHandler, cancellationToken);
            await _rabbitMQConnectionManager.StartConnectionAsync("Orders", cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _rabbitMQConnectionManager.DisposeAsync();
        }
    }
}