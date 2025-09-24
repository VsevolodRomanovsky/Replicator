using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.Application;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplications;

public class GetApplicationQueryHandler(
    IMapper mapper,
    IApplicationRepository repository): IRequestHandler<GetApplicationQuery, ApplicationViewModel>
{
    public async Task<ApplicationViewModel> Handle(GetApplicationQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetApplicationsAsync(cancellationToken);
        var resultDtos = mapper.Map<IEnumerable<ApplicationDto>>(entities);
        return new ApplicationViewModel { Applications = resultDtos };
    }
}