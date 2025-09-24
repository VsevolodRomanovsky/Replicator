using MediatR;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.ObjectDetail.Queries
{
    public class GetObjectDetailQueryHandler(IObjectDetailResolver detailResolver) :
        IRequestHandler<GetObjectDetailQuery, ObjectDetailViewModel>
    {
        public async Task<ObjectDetailViewModel> Handle(GetObjectDetailQuery request, CancellationToken cancellationToken)
        {
            return await detailResolver.ResolveAsync(request.RefObject, request.ObjectId, cancellationToken);
        }
    }
}
