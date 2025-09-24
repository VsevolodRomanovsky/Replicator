namespace Replicator.Dtos.Topology;

public record SiteNodeDto
{
    public Guid AppSiteId { get; init; }        // application_site.appsiteid
    public Guid SiteId { get; init; }           // site.siteid
    public required string AppSiteCode { get; init; }    // application_site.appsitecode
    public required string SiteName { get; init; }       // site.sitename
    public ApplicationDto Application { get; init; } = null!;
    public List<SiteNodeDto> Children { get; set; } = [];
}