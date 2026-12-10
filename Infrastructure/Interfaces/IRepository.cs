using OrdersWorkerService.Domain.Entities;

namespace OrdersWorkerService.Infrastructure.Interfaces
{
    public interface IRepository
    {
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}