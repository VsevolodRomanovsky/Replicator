using MediatR;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsDetail
{
    public class GetAppObjectsDetailQuery : IRequest<AppObjectsDetailViewModel>
    {
        public Guid ObjectId { get; set; }
    }
}
