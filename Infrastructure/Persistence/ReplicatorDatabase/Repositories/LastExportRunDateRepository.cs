using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Contracts.Repositories.Replicator;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories;

public class LastExportRunDateRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory)
    : ILastExportRunDateRepository
{
    public async Task<IEnumerable<LastExportRunDate>> GetLastExportRunDateAsync(Guid appObjDefId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.LastExportRunDates
            .Where(t => t.AppObjDefId == appObjDefId)
            .ToListAsync(cancellationToken);
    }

    public async Task<LastExportRunDate?> GetByIdAsync(Guid appObjDefId, Guid destinationSite,  CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.LastExportRunDates.
            FirstOrDefaultAsync(e => e.AppObjDefId == appObjDefId && e.DestinationSite == destinationSite, cancellationToken);
    }

    public async Task AddAsync(LastExportRunDate lastExportRunDate, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await context.LastExportRunDates.AddAsync(lastExportRunDate, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(LastExportRunDate lastExportRunDate, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        context.LastExportRunDates.Update(lastExportRunDate);
        await context.SaveChangesAsync(cancellationToken);
    }
}