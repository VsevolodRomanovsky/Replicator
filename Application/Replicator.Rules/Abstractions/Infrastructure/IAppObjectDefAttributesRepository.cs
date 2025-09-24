using Domain.Entities.Replicator;

namespace Replicator.Rules.Abstractions.Infrastructure;

public interface IAppObjectDefAttributesRepository
{
    Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesAsync(int defType, CancellationToken cancellationToken);
    Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesAsync(string? appObjectGuid, string? appObjectDefGuid, int defType,
        CancellationToken cancellationToken);
    
    public Task<IEnumerable<AppObjectDefAttribute>> GetAppObjectDefAttributesByAppObjDefIdAsync(Guid appObjDefId, CancellationToken cancellationToken);
}