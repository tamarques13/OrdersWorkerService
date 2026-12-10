using OrdersWorkerService.Domain.Entities;
using OrdersWorkerService.Infrastructure.Data;
using OrdersWorkerService.Infrastructure.Interfaces;

namespace OrdersWorkerService.Infrastructure.Repositories
{
    public class OrderRepository(AppDbContext dbContext) : IOrderRepository
    {
        private AppDbContext _dbContext = dbContext;

        public async Task AddAsync(Order order, CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.Orders.AddAsync(order, cancellationToken);
            }
            catch (Exception ex)
            {
                _dbContext.ChangeTracker.Clear();
                throw new Exception("Failed to Add Order to Orders Context.\n Error: \n -", ex);
            }
        }
    }
}