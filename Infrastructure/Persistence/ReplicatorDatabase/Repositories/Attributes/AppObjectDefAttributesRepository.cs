using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Rules.Abstractions.Infrastructure;
using ReplicatorDatabase.Context;
using ReplicatorDatabase.Repositories.Queries;

namespace ReplicatorDatabase.Repositories.Attributes;

public class AppObjectDefAttributesRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory)
    : IAppObjectDefAttributesRepository
{
    public async Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesAsync(int defType,
        CancellationToken cancellationToken)
    {
        return await GetAppObjectDefAttributesAsync(null, null, defType, cancellationToken);
    }

    public async Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesAsync(string? appObjectGuid, string? appObjectDefGuid, int defType,
        CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        switch (defType)
        {
            case 1:
                var exportQuery = new AppObjectDefAttributesExportQuery(context);
                return await exportQuery.ExecuteAsync(cancellationToken);
            case 2:
                var importQuery = new AppObjectDefAttributesImportQuery(context);
                return await importQuery.ExecuteAsync(cancellationToken);
            default:
                throw new ArgumentException("Invalid defType. Expected 1 or 2.", nameof(defType));
        }
    }

    public async Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesByAppObjDefIdAsync(Guid appObjDefId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        var query = context.AppObjectDefAttributes.AsQueryable();

        query = query.Where(t => t.AppObjDefId == appObjDefId);
        
        return await query.ToListAsync(cancellationToken);
    }
}