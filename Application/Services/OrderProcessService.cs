using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;
using OrdersWorkerService.Domain.Entities;
using OrdersWorkerService.Domain.Enums;
using OrdersWorkerService.Infrastructure.Data;

namespace OrdersWorkerService.Application.Services;

public class OrderProcessService(AppDbContext dbContext, ILogger<OrderProcessService> logger) : IOrderProcessService
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<OrderProcessService> _logger = logger;

    public async Task ProcessAsync(OrderMessageDto message, CancellationToken cancellationToken = default)
    {
        if (message.Currency != null && message.Items?.Count > 0)
        {
            var order = new Order(message.TotalAmount, Enum.Parse<CurrencyType>(message.Currency));

            foreach (var item in message.Items)
            {
                order.AddItem(new OrderItem(order.Id, item.Quantity, item.UnitPrice));
            }

            order.ValidateTotal();

            try
            {
                await _dbContext.Orders.AddAsync(order, cancellationToken);

                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save order {order.Id}.", ex);
            }
        }
        else
        {
            _logger.LogError(
                "Order Processing Failed.\n " +
                "Must Provide a Currency and/or OrderItems");
        }
    }
}