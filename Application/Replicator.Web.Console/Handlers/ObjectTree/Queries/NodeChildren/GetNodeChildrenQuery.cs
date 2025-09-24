using MediatR;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Handlers.ObjectTree.Queries.NodeChildren;

public class GetNodeChildrenQuery : IRequest<ObjectTreeViewModel?>
{
    public Guid ParentObjectTreeId { get; init; }
    
    // Этот ID нужен для передачи в резолвер, если потребуется.
    public Guid? ParentObjectId { get; init; }
}