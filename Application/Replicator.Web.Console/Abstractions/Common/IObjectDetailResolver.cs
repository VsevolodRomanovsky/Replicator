using Replicator.Web.Console.ViewModels.ObjectDetail;

namespace Replicator.Web.Console.Abstractions.Common
{
    public interface IObjectDetailResolver
    {
        Task<ObjectDetailViewModel?> ResolveAsync(int refObject, Guid ObjectId,
            CancellationToken cancellationToken);
    }
}
