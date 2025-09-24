using Domain.Entities.Replicator;

namespace Replicator.Rules.Abstractions.Infrastructure;

public interface IAppObjectRepository
{
    public Task<IEnumerable<AppObject>> GetAppObjectsByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken);
}