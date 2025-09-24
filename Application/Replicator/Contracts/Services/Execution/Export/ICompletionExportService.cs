using Replicator.Dtos.Export;

namespace Replicator.Contracts.Services.Execution.Export;

public interface ICompletionExportService
{
    Task CompleteExportAsync(ExportCompletionInfo info, CancellationToken cancellationToken);
}