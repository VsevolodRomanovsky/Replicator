using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObject;
using AppObjectsViewModel = Replicator.Web.Console.ViewModels.Objects.AppObjectsViewModel;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjects;

public class GetAppObjectsQueryHandler(IMapper mapper, IAppObjectRepository repository) : IRequestHandler<GetAppObjectsQuery, AppObjectsViewModel>
{
    public async Task<AppObjectsViewModel> Handle(GetAppObjectsQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetAppObjectsByApplicationIdAsync(request.ApplicationId, cancellationToken);

        var resultDtos = mapper.Map<IEnumerable<AppObjectDto>>(entities);
        
        return new AppObjectsViewModel { AppObjects = resultDtos };
    }
}