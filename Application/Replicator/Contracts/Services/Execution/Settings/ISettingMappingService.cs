using Replicator.Infrastructure;

namespace Replicator.Contracts.Services.Execution.Settings;

public interface ISettingMappingService
{
    Task<ISettingContext> GetSettingContextAsync(CancellationToken cancellationToken, string TypeCode);
}