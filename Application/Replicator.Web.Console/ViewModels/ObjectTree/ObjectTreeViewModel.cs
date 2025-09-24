using Replicator.Web.Console.DTOs.ObjectTree;

namespace Replicator.Web.Console.ViewModels.ObjectTree;

public class ObjectTreeViewModel
{
    public IEnumerable<ObjectTreeDto>? Objects { get; init; }
}