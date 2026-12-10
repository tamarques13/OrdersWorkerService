using OrdersWorkerService.Application.DTOs;

namespace OrdersWorkerService.Application.Interfaces
{
    public interface IOrderValidationService
    {
        IReadOnlyList<string> ValidateOrder(OrderMessageDto order);
    }
}