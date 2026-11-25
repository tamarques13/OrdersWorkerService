using OrdersWorkerService.src.Domain.Entities;

namespace OrdersWorkerService.src.Infrastructure.Interfaces
{
    public interface IRepository
    {
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}