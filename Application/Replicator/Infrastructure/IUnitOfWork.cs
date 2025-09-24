using Microsoft.EntityFrameworkCore;

namespace Replicator.Infrastructure;

public interface IUnitOfWork<TContext> where TContext : DbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}