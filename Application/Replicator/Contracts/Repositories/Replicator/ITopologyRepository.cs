using Domain.Models.Topology;

namespace Replicator.Contracts.Repositories.Replicator;

public interface ITopologyRepository
{
    Task<IEnumerable<SiteTopologyNode>> GetSiteTopologyAsync(CancellationToken cancellationToken);
}