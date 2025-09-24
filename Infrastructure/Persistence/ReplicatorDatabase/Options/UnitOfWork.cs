using Microsoft.EntityFrameworkCore;
using Replicator.Infrastructure;

namespace ReplicatorDatabase.Options;

public class UnitOfWork<TDbContext> : IUnitOfWork<TDbContext> where TDbContext : DbContext
{
    private readonly DbContext _dbContext;
    
    public UnitOfWork(TDbContext dbContext) =>
        _dbContext = dbContext;
    
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}