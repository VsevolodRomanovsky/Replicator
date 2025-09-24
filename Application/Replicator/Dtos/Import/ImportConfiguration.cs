namespace Replicator.Dtos.Import;

public record ImportConfiguration(
    string OriginalArchivePath,
    string TempFolder,
    IEnumerable<ImportTaskInfo> Tasks
);