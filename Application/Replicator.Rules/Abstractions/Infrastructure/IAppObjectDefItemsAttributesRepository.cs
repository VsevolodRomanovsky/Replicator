using Domain.Entities.Replicator;

namespace Replicator.Rules.Abstractions.Infrastructure;

public interface IAppObjectDefItemsAttributesRepository
{
    Task<IEnumerable<AppObjectDefItemAttribute>> GetAppObjectDefItemAttributesAsync(int defType, CancellationToken cancellationToken);
    Task<IEnumerable<AppObjectDefItemAttribute>> GetAppObjectDefItemAttributesByAppObjDefIdAsync(Guid appObjDefId, CancellationToken cancellationToken);
}