using OrdersWorkerService.src.Domain.Entities;
using OrdersWorkerService.src.Infrastructure.Data;
using OrdersWorkerService.src.Infrastructure.Interfaces;

namespace OrdersWorkerService.src.Infrastructure.Repositories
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