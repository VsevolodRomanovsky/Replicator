using Domain.Entities.Replicator;

namespace Replicator.Web.Console.Abstractions.Infrastructure
{
    public interface IAppObjectDefItemRepository
    {
        Task CreateAppObjectDefItemAsync(AppObjectDefItem appObjectDefItem, CancellationToken cancellationToken);
        Task DeleteAppObjectDefItemsAsync(Guid appObjectDefId, CancellationToken cancellationToken);
    }
}
