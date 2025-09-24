using Domain.Entities.Replicator;

namespace Replicator.Rules.Abstractions.Infrastructure;

public interface IAppObjectAttributesRepository
{
    public Task<IEnumerable<AppObjectAttribute>> GetAppObjectAttributesAsync(CancellationToken cancellationToken);
    
}