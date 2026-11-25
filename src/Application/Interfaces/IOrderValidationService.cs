using OrdersWorkerService.src.Application.DTOs;

namespace OrdersWorkerService.src.Application.Interfaces
{
    public interface IOrderValidationService
    {
        IReadOnlyList<string> ValidateOrder(OrderMessageDto order);
    }
}