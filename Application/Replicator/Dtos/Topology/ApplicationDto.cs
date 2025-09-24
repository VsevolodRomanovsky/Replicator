namespace Replicator.Dtos.Topology;

public record ApplicationDto
{
    public Guid ApplicationId { get; init; }
    public required string ApplicationGuid { get; init; } // application.guid
    public required string ApplicationName { get; init; } // application.name
}