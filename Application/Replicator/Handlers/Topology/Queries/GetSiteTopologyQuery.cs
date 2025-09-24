using MediatR;
using Replicator.ViewModels.Topology;

namespace Replicator.Handlers.Topology.Queries;

public record GetSiteTopologyQuery : IRequest<SiteTopologyViewModel>;