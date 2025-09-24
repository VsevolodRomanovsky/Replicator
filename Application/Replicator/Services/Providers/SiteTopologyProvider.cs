using MediatR;
using Replicator.Contracts.Providers;
using Replicator.Handlers.Topology.Queries;
using Replicator.ViewModels.Topology;

namespace Replicator.Services.Providers;

/// <summary>
/// Реализация <see cref="ISiteTopologyProvider"/>.
/// Инкапсулирует логику получения топологии через MediatR и кэширует
/// результат в рамках одного scope для предотвращения повторных запросов к БД.
/// </summary>
public class SiteTopologyProvider(IMediator mediator) : ISiteTopologyProvider
{
    private SiteTopologyViewModel? _cachedTopology;

    public async Task<SiteTopologyViewModel> GetTopologyAsync(CancellationToken cancellationToken)
    {
        if (_cachedTopology is not null)
        {
            return _cachedTopology;
        }

        _cachedTopology = await mediator.Send(new GetSiteTopologyQuery(), cancellationToken);
        return _cachedTopology;
    }
}