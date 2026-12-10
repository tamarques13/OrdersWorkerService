using OrdersWorkerService.Infrastructure.Interfaces;
using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;
using OrdersWorkerService.Domain.Entities;
using OrdersWorkerService.Domain.Enums;

namespace OrdersWorkerService.Application.Services
{
    public class OrderProcessService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IRepository repository,
        ILogger<OrderProcessService> logger)
        : IOrderProcessService
    {
        private readonly IOrderRepository _orderRepository = orderRepository;
        private readonly IOrderItemRepository _orderItemRepository = orderItemRepository;
        private readonly IRepository _repository = repository;
        private readonly ILogger<OrderProcessService> _logger = logger;

        public async Task ProcessAsync(OrderMessageDto message, CancellationToken cancellationToken = default)
        {
            if (message.Currency != null && message.Items?.Count > 0)
            {

                var order = new Order(message.TotalAmount, Enum.Parse<CurrencyType>(message.Currency));
                var orderItem = new List<OrderItem>();

                foreach (var item in message.Items) orderItem.Add(new OrderItem(order.Id, item.Quantity, item.UnitPrice));

                try
                {
                    await _orderRepository.AddAsync(order, cancellationToken);

                    // LIST IS ABLE TO BE MODIFIED BY ALL
                    foreach (var item in orderItem) await _orderItemRepository.AddAsync(item, cancellationToken);

                    await _repository.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to save order {order.Id}.", ex);
                }
            }
            else
            {
                _logger.LogError("Order Processing Failed.\n Must Provide a Currency and/or OrderItems");
            }
        }
    }
}