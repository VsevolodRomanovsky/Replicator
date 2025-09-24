using Replicator.Web.Console.DTOs.ObjectTree;
using Replicator.Web.Console.ViewModels.ObjectTree;

namespace Replicator.Web.Console.Abstractions.Common;

public interface IObjectResolver
{
    Task<ObjectTreeViewModel?> ResolveAsync(ObjectTreeDto objectTreeDto, CancellationToken cancellationToken);
}