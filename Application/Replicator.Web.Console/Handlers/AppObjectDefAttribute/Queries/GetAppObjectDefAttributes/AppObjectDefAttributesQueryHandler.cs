using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObjectDefAttributes;
using Replicator.Web.Console.ViewModels.Objects;


namespace Replicator.Web.Console.Handlers.AppObjectDefAttribute.Queries.GetAppObjectDefAttributes;

public class AppObjectDefAttributesQueryHandler(IMapper mapper, IAppObjectDefAttributesRepository repository): IRequestHandler<AppObjectDefAttributesQuery, AppObjectDefAttributeViewModel>
{
    public async Task<AppObjectDefAttributeViewModel> Handle(AppObjectDefAttributesQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetAppObjectDefAttributesByAppObjDefIdAsync(request.AppObjDefId, cancellationToken);
        
        var resultDtos = mapper.Map<IEnumerable<AppObjectDefAttributeDto>>(entities);
        
        return new AppObjectDefAttributeViewModel { AppObjectDefAttributes = resultDtos };
    }
}