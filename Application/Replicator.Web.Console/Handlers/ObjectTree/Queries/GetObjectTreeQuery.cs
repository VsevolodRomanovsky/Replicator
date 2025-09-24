using MediatR;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Handlers.ObjectTree.Query;

public class GetObjectTreeQuery: IRequest<ObjectTreeViewModel>
{
    public Guid? ObjectTreeId { get; init; }
}