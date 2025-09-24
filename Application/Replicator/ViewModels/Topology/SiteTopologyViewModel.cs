using Replicator.Dtos.Topology;

namespace Replicator.ViewModels.Topology;

public record SiteTopologyViewModel
{
    public SiteNodeDto CurrentSiteNode { get; init; } = null!;
    public IReadOnlyList<SiteNodeDto> DestinationSiteNodes { get; init; } = [];
}