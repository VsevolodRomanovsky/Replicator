using MediatR;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Dtos.Topology;
using Replicator.ViewModels.Topology;

namespace Replicator.Handlers.Topology.Queries;

public class GetSiteTopologyQueryHandler(ITopologyRepository topologyRepository) 
    : IRequestHandler<GetSiteTopologyQuery, SiteTopologyViewModel>
{
    public async Task<SiteTopologyViewModel> Handle(GetSiteTopologyQuery request, CancellationToken cancellationToken)
    {
        var flatNodes = (await topologyRepository.GetSiteTopologyAsync(cancellationToken)).ToList();
        
        var nodeDtos = flatNodes.ToDictionary(
            node => node.AppSiteId,
            node => new SiteNodeDto
            {
                AppSiteId = node.AppSiteId,
                SiteId = node.SiteId,
                AppSiteCode = node.AppSiteCode,
                SiteName = node.SiteName,
                Application = new ApplicationDto
                {
                    ApplicationId = node.ApplicationId,
                    ApplicationGuid = node.ApplicationGuid,
                    ApplicationName = node.ApplicationName
                }
            });

        var rootNodeDto = nodeDtos.Values.FirstOrDefault(n => flatNodes.First(fn => fn.AppSiteId == n.AppSiteId).IsCurrentSite);

        if (rootNodeDto == null)
            throw new InvalidOperationException("Текущий узел сайта не удалось идентифицировать по данным топологии.");

        // Логика построения дерева
        foreach (var nodeDto in nodeDtos.Values)
        {
            var parentId = flatNodes.FirstOrDefault(n => n.AppSiteId == nodeDto.AppSiteId)?.ParentAppSiteId;
            if (parentId.HasValue && nodeDtos.TryGetValue(parentId.Value, out var parentNode))
            {
                parentNode.Children.Add(nodeDto);
            }
        }
        
        // Отдаем модель, где корень явно определен
        return new SiteTopologyViewModel
        {
            CurrentSiteNode = rootNodeDto,
            DestinationSiteNodes = rootNodeDto.Children
        };
    }
}