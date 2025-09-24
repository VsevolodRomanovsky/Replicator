namespace Replicator.Models;

public record ExportResult
{
    public ExportMetadata? Metadata { get; set; }
    public required IEnumerable<Dictionary<string, object?>> Data { get; init; }
}