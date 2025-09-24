using MediatR;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefDetail
{
    public class GetAppObjectDefDetailQuery : IRequest<AppObjectDefDetailViewModel>
    {
        public Guid AppObjDefId { get; set; }
    }
}
