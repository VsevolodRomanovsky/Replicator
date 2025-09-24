namespace Replicator.CommandLine.Dto;

public record PasswordInputResult
{
    public string? Password { get; init; }
    public bool ResetRequested { get; init; }
}