using Replicator.Models;

namespace Replicator.ViewModels;

public record AmsrComposeViewModel
{
    public Guid GuidPackageGuid { get; set; }
    public required string AppCode { get; set; }
    public required string SourceSite { get; set; }
    public required string DestinationSite { get; set; }
    public IList<AmsrComposeItemModel> AmsrComposeItems { get; init; } = [];
}