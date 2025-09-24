namespace Replicator.Dtos.Export;

// DTO для передачи всей конфигурации экспорта
public record ExportConfiguration(
    string TempFolder,
    string PendingFolder,
    string ArchiveFolder,
    IReadOnlyList<ExportTaskInfo> Tasks,
    string AppGuid,             // Guid приложения, напр. "AMS-C"
    string SourceSiteCode,      // Код сайта источника
    string DestinationSiteCode  // Код сайта получателя
);