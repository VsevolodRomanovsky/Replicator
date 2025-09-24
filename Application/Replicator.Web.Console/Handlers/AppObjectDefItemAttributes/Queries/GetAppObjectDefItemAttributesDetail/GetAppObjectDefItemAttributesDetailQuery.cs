using MediatR;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesDetail
{
    public class GetAppObjectDefItemAttributesDetailQuery : IRequest<AppObjectDefItemAttributeDetailViewModel>
    {
        public Guid AppObjDefItemId { get; init; }
    }
}
