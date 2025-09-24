using AutoMapper;
using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesList
{
    public class GetAppObjectDefItemAttributesListQueryHandler(IMapper mapper, IAppObjectDefItemsAttributesWebRepository repository) :
        IRequestHandler<GetAppObjectDefItemAttributesListQuery, AppObjectDefItemAttributesListViewModel>
    {
        public async Task<AppObjectDefItemAttributesListViewModel> Handle(GetAppObjectDefItemAttributesListQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetAppObjectDefItemAttributesListByAppObjDefIdAsync(request.AppObjDefId, cancellationToken);

            return new AppObjectDefItemAttributesListViewModel { AppObjectDefItemAttributes = entities };
        }
    }
}
