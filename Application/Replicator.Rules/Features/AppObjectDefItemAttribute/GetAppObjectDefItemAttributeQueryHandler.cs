using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Rules.DTOs;
using Replicator.Rules.ViewModels;

namespace Replicator.Rules.Features.AppObjectDefItemAttribute;

public class GetAppObjectDefItemAttributeQueryHandler(IMapper mapper, IAppObjectDefItemsAttributesRepository repository):
    IRequestHandler<GetAppObjectDefItemAttributeQuery, AppObjectDefItemAttributeViewModel>
{
    public async Task<AppObjectDefItemAttributeViewModel> Handle(GetAppObjectDefItemAttributeQuery request, CancellationToken cancellationToken)
    {
        var entities = await repository.GetAppObjectDefItemAttributesByAppObjDefIdAsync(request.AppObjDefItemAttrId, cancellationToken);
        
        var resultDtos = mapper.Map<IEnumerable<AppObjectDefItemAttributesDto>>(entities);
        
        return new AppObjectDefItemAttributeViewModel { AppObjectDefItemAttributes = resultDtos };
    }
}