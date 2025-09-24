using Replicator.Dtos.Import;

namespace Replicator.Contracts.Services.Execution.Import;

public interface IDataImportProcessor
{
    Task ProcessImportTaskAsync(ImportTaskInfo taskInfo, CancellationToken cancellationToken);
}