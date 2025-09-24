using Replicator.Dtos.Export;

namespace Replicator.Contracts.Services.Execution.Export;

public interface IDataExportProcessor
{
    Task<ExportResultTable?> ProcessTableAsync(ExportTaskInfo taskInfo, string tempFolder, CancellationToken cancellationToken);
}