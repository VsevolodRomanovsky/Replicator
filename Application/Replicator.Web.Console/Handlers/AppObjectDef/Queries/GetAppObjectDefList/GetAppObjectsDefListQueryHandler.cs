using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObjectDef;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefList
{
    public class GetAppObjectsDefListQueryHandler(IMapper mapper, IAppObjectDefsRepository repository) : IRequestHandler<GetAppObjectsDefListQuery, AppObjectsDefListViewModel>
    {
        public async Task<AppObjectsDefListViewModel> Handle(GetAppObjectsDefListQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetAppObjectsDefByObjectIdAsync(request.ObjectId, cancellationToken);

            var resultDtos = mapper.Map<IEnumerable<AppObjectDefListDto>>(entities);

            return new AppObjectsDefListViewModel { AppObjectsDef = resultDtos };
        }
    }
}
