namespace OrdersWorkerService.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public Order Order { get; private set; } = null!;

    private const int MaxDecimalPlaces = 2;
    private OrderItem() { }

    public OrderItem(Guid orderId, int quantity, decimal unitPrice)
    {

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Quantity must be greater than zero.");
        }

        if (unitPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), $"{nameof(unitPrice)} cannot be negative.");
        }

        if (decimal.Round(unitPrice, MaxDecimalPlaces) != unitPrice)
        { 
            throw new ArgumentOutOfRangeException(nameof(unitPrice), $"{nameof(unitPrice)} can have at most {MaxDecimalPlaces} decimal places.");
        }

        Id = Guid.NewGuid();
        OrderId = orderId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}