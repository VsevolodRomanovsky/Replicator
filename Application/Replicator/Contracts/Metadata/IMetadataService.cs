using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Contracts.Metadata;

public interface IMetadataService
{
    Task<PackageMetadataAttributesViewModel> GetMetadataAsync(CancellationToken cancellationToken);
}