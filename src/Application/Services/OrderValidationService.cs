using OrdersWorkerService.src.Application.DTOs;
using OrdersWorkerService.src.Application.Interfaces;
using OrdersWorkerService.src.Domain.Enums;

namespace OrdersWorkerService.src.Application.Services
{
    public class OrderValidationService : IOrderValidationService
    {
        private const int MaxDecimalPlaces = 2;

        public IReadOnlyList<string> ValidateOrder(OrderMessageDto order)
        {
            ArgumentNullException.ThrowIfNull(order);

            var errors = new List<string>();

            ValidateOrderFields(order, errors);
            ValidateOrderItems(order, errors);

            return errors;
        }

        private static void ValidateOrderFields(OrderMessageDto order, List<string> errors)
        {
            if (!Enum.TryParse<CurrencyType>(order.Currency, out var currency)
                || !Enum.IsDefined(currency))
            {
                errors.Add($"Currency must be a supported value: {string.Join(", ", Enum.GetNames<CurrencyType>())}.");
            }

            if (order.TotalAmount < 0)
                errors.Add($"{nameof(order.TotalAmount)} cannot be negative.");

            if (decimal.Round(order.TotalAmount, MaxDecimalPlaces) != order.TotalAmount)
                errors.Add($"{nameof(order.TotalAmount)} can have at most {MaxDecimalPlaces} decimal places.");
        }

        private static void ValidateOrderItems(OrderMessageDto order, List<string> errors)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                errors.Add("The order must contain at least one item.");
                return;
            }

            decimal calculatedTotal = 0;

            foreach (var item in order.Items!)
            {
                if (item == null)
                {
                    errors.Add("The order contains a null item.");
                    continue;
                }

                if (item.Quantity <= 0)
                    errors.Add("Quantity must be greater than zero.");

                if (item.UnitPrice < 0)
                    errors.Add($"{nameof(item.UnitPrice)} cannot be negative.");

                if (decimal.Round(item.UnitPrice, MaxDecimalPlaces) != item.UnitPrice)
                    errors.Add($"{nameof(item.UnitPrice)} can have at most {MaxDecimalPlaces} decimal places.");

                calculatedTotal += item.Quantity * item.UnitPrice;
            }

            if (calculatedTotal != order.TotalAmount)
                errors.Add("TotalAmount does not match the sum of the item amounts.");
        }
    }
}