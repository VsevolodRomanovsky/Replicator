using MediatR;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefDetail
{
    public class GetAppObjectDefDetailQueryHandler(IAppObjectDefsWebRepository repository) :
        IRequestHandler<GetAppObjectDefDetailQuery, AppObjectDefDetailViewModel>
    {
        public async Task<AppObjectDefDetailViewModel> Handle(GetAppObjectDefDetailQuery request, CancellationToken cancellationToken)
        {
            return new AppObjectDefDetailViewModel
            {
                AppObjectDef = await repository.GetAppObjectDefDetailAsync(request.AppObjDefId, cancellationToken)
            };
        }
    }
}
