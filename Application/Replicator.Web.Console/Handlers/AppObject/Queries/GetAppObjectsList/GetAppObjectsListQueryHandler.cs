using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObject;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsList;
public class GetAppObjectsListQueryHandler(IMapper mapper,
    IAppObjectRepository repository) : IRequestHandler<GetAppObjectsListQuery, AppObjectListViewModel>
{
    public async Task<AppObjectListViewModel> Handle(GetAppObjectsListQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetAppObjectsByApplicationIdAsync(request.ApplicationId, cancellationToken);

        var resultDtos = mapper.Map<IEnumerable<AppObjectListDto>>(entities);

        return new AppObjectListViewModel { AppObjects = resultDtos };
    }
}

