using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectList;

namespace Replicator.Web.Console.Abstractions.Common;

public interface IObjectListResolver
{
    Task<ObjectListViewModel?> ResolveAsync(ObjectTreeDto objectTreeDto, CancellationToken cancellationToken);
}