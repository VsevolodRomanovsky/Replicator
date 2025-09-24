using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.Application;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplicationList;

public class GetApplicationListQueryHandler(IMapper mapper,
    IApplicationRepository repository) :  IRequestHandler<GetApplicationListQuery, ApplicationListViewModel>
{
    public async Task<ApplicationListViewModel> Handle(GetApplicationListQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetApplicationsAsync(cancellationToken);
        var resultDtos = mapper.Map<IEnumerable<ApplicationListDto>>(entities);
        return new ApplicationListViewModel { Applications = resultDtos };
    }
}