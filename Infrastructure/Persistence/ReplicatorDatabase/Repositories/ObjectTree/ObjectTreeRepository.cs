using Microsoft.EntityFrameworkCore;
using Replicator.Web.Console.Abstractions.Infrastructure;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.ObjectTree;

public class ObjectTreeRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : IObjectTreeRepository
{
    public async Task<IEnumerable<Domain.Entities.Replicator.ObjectTree>> GetObjectsAsync(Guid? objectTreeId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var query = context.ObjectTree.AsQueryable();

        query = objectTreeId.HasValue ? query.Where(t => t.ParentId == objectTreeId.Value) : query.Where(t => t.ParentId == null);

        return await query.ToListAsync(cancellationToken);
    }
}