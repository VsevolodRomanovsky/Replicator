using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesDetail
{
    public class GetAppObjectDefItemAttributesDetailQueryHandler(IAppObjectDefItemsAttributesWebRepository repository) :
        IRequestHandler<GetAppObjectDefItemAttributesDetailQuery, AppObjectDefItemAttributeDetailViewModel>
    {
        public async Task<AppObjectDefItemAttributeDetailViewModel> Handle(GetAppObjectDefItemAttributesDetailQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetAppObjectDefItemAttributeAsync(request.AppObjDefItemId, cancellationToken);

            return new AppObjectDefItemAttributeDetailViewModel { AppObjectDefItemAttribute = entity };
        }
    }
}
