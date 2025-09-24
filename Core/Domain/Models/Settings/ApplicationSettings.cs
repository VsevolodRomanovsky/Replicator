namespace Domain.Models.Settings;

public record ApplicationSettings
{
    public DatabaseSettings Database { get; init; } = new();
    public FolderSettings Folder { get; init; } = new();
}