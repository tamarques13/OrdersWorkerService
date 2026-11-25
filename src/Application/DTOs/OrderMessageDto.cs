namespace OrdersWorkerService.src.Application.DTOs;

public class OrderMessageDto
{
    public DateTimeOffset OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Currency { get; set; }
    public List<OrderItemDto>? Items { get; set; }
}
