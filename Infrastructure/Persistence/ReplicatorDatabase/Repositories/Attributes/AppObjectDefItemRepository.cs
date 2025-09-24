using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Web.Console.Abstractions.Infrastructure;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Attributes
{
    public class AppObjectDefItemRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : IAppObjectDefItemRepository
    {
        public async Task CreateAppObjectDefItemAsync(AppObjectDefItem appObjectDefItem, CancellationToken cancellationToken)
        {
            await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            context.AppObjectDefItems.Add(appObjectDefItem);
            await context.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAppObjectDefItemsAsync(Guid appObjectDefId, CancellationToken cancellationToken)
        {
            await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

            var items = await context.AppObjectDefItems
                .Where(x => x.AppObjDefId == appObjectDefId)
                .ToListAsync(cancellationToken);

            if (!items.Any())
                return;

            foreach (var item in items)
            {
                item.Status = 9;
                item.Deleted = DateTime.Now;
            }

            await context.SaveChangesAsync(cancellationToken);
        }

    }
}
