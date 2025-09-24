using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsDetail
{
    public class GetAppObjectsDetailQueryHandler(IAppObjectWebRepository repository) :
        IRequestHandler<GetAppObjectsDetailQuery, AppObjectsDetailViewModel>
    {
        public async Task<AppObjectsDetailViewModel> Handle(GetAppObjectsDetailQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetAppObjectDetailAsync(request.ObjectId, cancellationToken);

            return new AppObjectsDetailViewModel { AppObject = entities };
        }
    }
}
