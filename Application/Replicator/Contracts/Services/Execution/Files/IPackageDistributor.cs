using Replicator.Dtos.Export;

namespace Replicator.Contracts.Services.Execution.Files;

public interface IPackageDistributor
{
    /// <summary>
    /// Архивирует, копирует и очищает исходные файлы пакета экспорта.
    /// </summary>
    Task DistributeAsync(ExportCompletionInfo info);
}