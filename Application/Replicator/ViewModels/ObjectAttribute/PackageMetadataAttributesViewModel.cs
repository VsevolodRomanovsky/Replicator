using Replicator.Dtos.Attributes;

namespace Replicator.ViewModels.ObjectAttribute;

public record PackageMetadataAttributesViewModel
{
    public IEnumerable<PackageMetadataAttributesDto>? PackageMetadataAttributes { get; init; }
}