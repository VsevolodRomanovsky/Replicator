using MediatR;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.ObjectDetail.Queries
{
    public class GetObjectDetailQuery : IRequest<ObjectDetailViewModel>
    {
        public int RefObject { get; set; }
        public Guid ObjectId { get; set; }
    }
}
