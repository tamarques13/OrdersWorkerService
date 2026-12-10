using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;

namespace OrdersWorkerService.Application.Services;

public class OrderMessageHandlerService(IServiceScopeFactory serviceScopeFactory) : IMessageHandlerService<OrderMessageDto>
{
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

    public async Task HandleAsync(OrderMessageDto payload, CancellationToken cancellationToken)
    {
        await using var scope = _serviceScopeFactory.CreateAsyncScope();

        var orderProcessService = scope.ServiceProvider.GetRequiredService<IOrderProcessService>();

        await orderProcessService.ProcessAsync(payload, cancellationToken);    
    }
}