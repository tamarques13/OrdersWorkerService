using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;

namespace OrdersWorkerService.Application.Services
{
    public class OrderMessageHandlerService(IServiceScopeFactory serviceScopeFactory) : IMessageHandlerService<OrderMessageDto>
    {
        //private readonly IOrderValidationService _orderValidationService = orderValidationService;
        private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

        public async Task HandleAsync(OrderMessageDto payload, CancellationToken cancellationToken)
        {
            // This will be inside the domain entity
            // -------------------------------------

            //var errors = _orderValidationService.ValidateOrder(payload);

            //if (errors.Count > 0)
            //{
            //    _logger.LogWarning("\n Order invalid:\n - {Errors}", string.Join("\n - ", errors));

            //    await channel.BasicNackAsync(args.DeliveryTag, multiple: false, requeue: false);
            //}

            await using var scope = _serviceScopeFactory.CreateAsyncScope();

            var orderProcessService = scope.ServiceProvider.GetRequiredService<IOrderProcessService>();

            await orderProcessService.ProcessAsync(payload, cancellationToken);    
        }
    }
}
