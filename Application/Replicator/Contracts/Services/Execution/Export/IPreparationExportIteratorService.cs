using Replicator.Dtos.Export;

namespace Replicator.Contracts.Services.Execution.Export;

public interface IPreparationExportIteratorService
{
    Task<List<ExportConfiguration>> CreateAllConfigurationsAsync(CancellationToken cancellationToken);
}