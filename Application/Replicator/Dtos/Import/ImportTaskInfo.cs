namespace Replicator.Dtos.Import;

public record ImportTaskInfo
{
    // Информация о задаче
    public decimal Order { get; init; }
    public Guid AppObjectId { get; init; }
    public Guid AppObjectDefId { get; init; }
    public string TableTarget { get; init; } = string.Empty;
    public string UpdateMethod { get; init; } = string.Empty;
    public bool IsEncodeDeptRequired { get; init; } 
    public bool InstFilter {get; init; }
    // Информация о файлах
    public string DataFilePath { get; init; } = string.Empty;
    public string SchemaFilePath { get; init; } = string.Empty;
}