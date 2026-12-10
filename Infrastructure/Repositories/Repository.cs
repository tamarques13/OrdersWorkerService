using OrdersWorkerService.Domain.Entities;
using OrdersWorkerService.Infrastructure.Data;
using OrdersWorkerService.Infrastructure.Interfaces;

namespace OrdersWorkerService.Infrastructure.Repositories
{
    public class Repository(AppDbContext dbContext) : IRepository
    {
        private AppDbContext _dbContext = dbContext;

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _dbContext.ChangeTracker.Clear();
                throw new Exception("Failed to Save Changes in Database.\n Error: \n -", ex);
            }
        }
    }
}