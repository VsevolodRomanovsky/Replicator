using AutoMapper;
using MediatR;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Rules.Abstractions.ViewModels;
using Replicator.Rules.ViewModels;
using Replicator.Rules.DTOs;

namespace Replicator.Rules.Features.GetCombinedAttributes;

public class GetCombinedAppAttributesQueryHandler(
    IMapper mapper,
    IAppObjectAttributesRepository objectAttributesRepository,
    IAppObjectDefAttributesRepository objectDefAttributesRepository,
    IAppObjectDefItemsAttributesRepository  objectDefItemsAttributesRepository)
    : IRequestHandler<GetCombinedAppAttributesQuery, ICombinedAppAttributesViewModel>
{
    public async Task<ICombinedAppAttributesViewModel> Handle(GetCombinedAppAttributesQuery request, CancellationToken cancellationToken)
    {
        var attributesTask = objectAttributesRepository.GetAppObjectAttributesAsync(cancellationToken);
        var defAttributesTask = objectDefAttributesRepository.GetAppObjectDefAttributesAsync(request.AppObjectGuid, request.AppObjectDefGuid, request.DefType, cancellationToken);
        var defItemsAttributesTask = objectDefItemsAttributesRepository.GetAppObjectDefItemAttributesAsync(request.DefType, cancellationToken);
        
        await Task.WhenAll(attributesTask, defAttributesTask).ConfigureAwait(false);
        
        var attributesResult = await attributesTask.ConfigureAwait(false);
        var defAttributesResult = await defAttributesTask.ConfigureAwait(false);
        var defItemsAttributesResult = await defItemsAttributesTask.ConfigureAwait(false);

        var attributes = mapper.Map<IEnumerable<AppObjectAttributesDto>>(attributesResult);
        var defAttributes = mapper.Map<IEnumerable<AppObjectDefAttributesDto>>(defAttributesResult);
        var defItemsAttributes = mapper.Map<IEnumerable<AppObjectDefItemAttributesDto>>(defItemsAttributesResult);
        
        return new CombinedAppAttributesViewModel 
        { 
            AppObjectAttributes = attributes,
            AppObjectDefAttributes = defAttributes,
            AppObjectDefItemAttributes = defItemsAttributes
        };
    }
}