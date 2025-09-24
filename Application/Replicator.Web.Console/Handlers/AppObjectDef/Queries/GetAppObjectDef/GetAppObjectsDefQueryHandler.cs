using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObjectDef;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDef;

public class GetAppObjectsDefQueryHandler(IMapper mapper, IAppObjectDefsRepository repository):  IRequestHandler<GetAppObjectsDefQuery, AppObjectsDefViewModel>
{
    public async Task<AppObjectsDefViewModel> Handle(GetAppObjectsDefQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetAppObjectsDefByObjectIdAsync(request.ObjectId, cancellationToken);
        
        var resultDtos = mapper.Map<IEnumerable<AppObjectDefDto>>(entities);
        
        return new AppObjectsDefViewModel { AppObjectsDef = resultDtos };
    }
}