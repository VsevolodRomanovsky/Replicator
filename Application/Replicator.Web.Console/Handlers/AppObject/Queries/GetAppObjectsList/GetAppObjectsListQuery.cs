using MediatR;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjectsList
{
    public class GetAppObjectsListQuery : IRequest<AppObjectListViewModel>
    {
        public Guid ApplicationId { get; set; }
    }
}
