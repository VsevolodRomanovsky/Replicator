using Domain.Entities.Replicator;

namespace Replicator.Web.Console.Abstractions.Infrastructure;

public interface IObjectTreeRepository
{
    Task<IEnumerable<ObjectTree>> GetObjectsAsync(Guid? objectTreeId, CancellationToken cancellationToken);
}