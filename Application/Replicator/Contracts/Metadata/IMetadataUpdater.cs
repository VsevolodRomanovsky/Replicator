using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Contracts.Metadata;
public interface IMetadataUpdater
{
    Task UpdateLastExportRunDateAsync(PackageMetadataAttributesViewModel metadata, CancellationToken cancellationToken);
}