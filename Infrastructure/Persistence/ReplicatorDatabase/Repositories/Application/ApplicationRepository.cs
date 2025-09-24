using Microsoft.EntityFrameworkCore;
using Replicator.Web.Console.Abstractions.Infrastructure;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Application;

public class ApplicationRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory): IApplicationRepository
{
    public async Task<IEnumerable<Domain.Entities.Replicator.Application>> GetApplicationsAsync(CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Applications
            .Where(x => x.Status != 9)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
    public async Task<Domain.Entities.Replicator.Application> GetApplicationAsync(Guid applicationId,
        CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Applications
            .Where(a => a.ApplicationId == applicationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task CreateApplicationAsync(
    Domain.Entities.Replicator.Application application,CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.Applications.Add(application);
        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task DeleteApplicationAsync(Guid applicationId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.Applications
            .FirstOrDefaultAsync(x => x.ApplicationId == applicationId, cancellationToken);

        if (entity is null)
            return; 

        entity.Status = 9;           
        entity.Deleted = DateTime.Now;  

        await context.SaveChangesAsync(cancellationToken);
    }
}