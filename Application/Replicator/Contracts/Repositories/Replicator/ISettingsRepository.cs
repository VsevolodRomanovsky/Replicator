using Domain.Entities.Replicator;

namespace Replicator.Contracts.Repositories.Replicator;

public interface ISettingsRepository
{
    Task<IEnumerable<Setting>> GetSettingsAsync(CancellationToken cancellationToken, string typeCode);
}