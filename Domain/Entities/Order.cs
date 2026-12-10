using OrdersWorkerService.Domain.Enums;

namespace OrdersWorkerService.Domain.Entities;

public class Order
{
    private const int MaxDecimalPlaces = 2;
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set; }
    public DateTime OrderDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public CurrencyType Currency { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(decimal totalAmount, CurrencyType currencyType)
    {
        if (totalAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalAmount));
        } 

        if (decimal.Round(totalAmount, MaxDecimalPlaces) != totalAmount)
        {
            throw new ArgumentOutOfRangeException(nameof(totalAmount), $"{nameof(totalAmount)} can have at most {MaxDecimalPlaces} decimal places.");
        }

        if (!Enum.IsDefined(currencyType))
        { 
            throw new ArgumentException(
                $"Invalid Currency type: {currencyType}\n" +
                $"Currency must be a supported value: {string.Join(", ", Enum.GetNames<CurrencyType>())}.");
        }

        Id = Guid.NewGuid();
        OrderDate = DateTime.UtcNow;
        TotalAmount = totalAmount;
        Currency = currencyType;
    }

    public void AddItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _items.Add(item);
    }

    public void ValidateTotal()
    {
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("An order must contain at least one item.");
        }

        var calculatedTotal = _items.Sum(item => item.Quantity * item.UnitPrice);

        if (calculatedTotal != TotalAmount)
        {
            throw new InvalidOperationException("TotalAmount must equal the sum of the order items.");
        }
    }
}