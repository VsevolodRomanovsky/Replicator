namespace Replicator.Dtos.Import;

/// <summary>
/// Содержит мета-информацию об одном ZIP-архиве, найденном для импорта.
/// </summary>
public record PackageToProcessInfo
{
    public required string FilePath { get; init; }
    public DateTime Timestamp { get; init; }
    public required string PackageName { get; init; }
}