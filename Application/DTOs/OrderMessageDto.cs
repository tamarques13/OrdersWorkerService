namespace OrdersWorkerService.Application.DTOs;

public class OrderMessageDto
{
    public DateTimeOffset OrderDate { get; init; }
    public decimal TotalAmount { get; init; }
    public string? Currency { get; init; }
    public List<OrderItemDto>? Items { get; init; }
}
