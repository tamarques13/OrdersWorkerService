namespace OrdersWorkerService.Application.DTOs;

public class OrderItemDto
{
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}