using MediatR;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Handlers.ObjectList;

public class GetObjectListQuery : IRequest<ObjectListViewModel?>
{
    public Guid ParentObjectTreeId { get; init; }
    public Guid ParentObjectId { get; init; }
}