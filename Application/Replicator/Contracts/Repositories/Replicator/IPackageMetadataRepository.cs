using Domain.Models.Attributes;

namespace Replicator.Contracts.Repositories.Replicator;

public interface IPackageMetadataRepository
{
    Task<IEnumerable<PackageMetadataAttributesItem>> GetPackageMetadataAsync(CancellationToken cancellationToken);
}