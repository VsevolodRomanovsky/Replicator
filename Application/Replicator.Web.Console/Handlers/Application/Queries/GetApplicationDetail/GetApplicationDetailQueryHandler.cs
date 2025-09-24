using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.Application;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplicationDetail
{
    public class GetApplicationDetailQueryHandler(IMapper mapper,
        IApplicationRepository repository) : IRequestHandler<GetApplicationDetailQuery, ApplicationDetailViewModel>
    {
        public async Task<ApplicationDetailViewModel> Handle(GetApplicationDetailQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetApplicationAsync(request.ApplicationId, cancellationToken);
            var resultDtos = mapper.Map<ApplicationDetailDto>(entities);
            return new ApplicationDetailViewModel { Application = resultDtos };
        }
    }
}
