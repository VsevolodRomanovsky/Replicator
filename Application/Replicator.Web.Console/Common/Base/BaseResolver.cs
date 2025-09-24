using MediatR;
using Replicator.Web.Console.Abstractions.Mappers;
using Replicator.Web.Console.ViewModels.ObjectList;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Common.Base;

/// <summary>
/// Абстрактный базовый класс для резолверов, который инкапсулирует
/// общую логику вызова MediatR и последующего маппинга результата.
/// </summary>
public abstract class BaseResolver(IMediator mediator, IMapperFactory mapperFactory)
{
    protected async Task<TViewModel?> SendQueryAsync<TViewModel>(IRequest<TViewModel> query, CancellationToken cancellationToken)
    {
        return await mediator.Send(query, cancellationToken);
    }
}