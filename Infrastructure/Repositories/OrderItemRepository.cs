using OrdersWorkerService.Domain.Entities;
using OrdersWorkerService.Infrastructure.Data;
using OrdersWorkerService.Infrastructure.Interfaces;

namespace OrdersWorkerService.Infrastructure.Repositories
{
    public class OrderItemRepository(AppDbContext dbContext) : IOrderItemRepository
    {
        private AppDbContext _dbContext = dbContext;

        public async Task AddAsync(OrderItem orderItem, CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.OrderItems.AddAsync(orderItem, cancellationToken);
            }
            catch (Exception ex)
            {
                _dbContext.ChangeTracker.Clear();
                throw new Exception("Failed to Add OrderItem to OrderItems Context.\n Error: \n -", ex);
            }
        }
    }
}       