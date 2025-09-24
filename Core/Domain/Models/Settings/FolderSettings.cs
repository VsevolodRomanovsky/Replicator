namespace Domain.Models.Settings;

public record FolderSettings
{
    public string ExpTemp { get; init; } = string.Empty;
    public string ExpPending { get; init; } = string.Empty;
    public string ExpArchive { get; init; } = string.Empty;
    public string ImpTemp { get; init; } = string.Empty;
    public string ImpPending { get; init; } = string.Empty;
    public string ImpArchive { get; init; } = string.Empty;
}