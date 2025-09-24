using MediatR;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Handlers.ObjectList.Queries.GetChildrenObjectList
{
    public class GetChildrenObjectListQuery : IRequest<ObjectListViewModel>
    {
        public Guid ObjectTreeId { get; init; }
        public Guid ObjectId { get; init; }
    }
}
