namespace Domain.Models.Settings;

public record DatabaseSettings
{
    public string ConnSource { get; init; } = string.Empty;
    public string ConnDatabase { get; init; } = string.Empty;
    public string ConnPort { get; init; } = string.Empty;
    public string ConnUserId { get; init; } = string.Empty;
    public string ConnPassword { get; init; } = string.Empty;
}