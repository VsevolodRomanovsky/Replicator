using Domain.Entities.Replicator;

namespace Replicator.Rules.Abstractions.Infrastructure;

public interface IAppObjectDefsRepository
{
    public Task<IEnumerable<AppObjectDef>> GetAppObjectsDefByObjectIdAsync(Guid objectId, CancellationToken cancellationToken);
}