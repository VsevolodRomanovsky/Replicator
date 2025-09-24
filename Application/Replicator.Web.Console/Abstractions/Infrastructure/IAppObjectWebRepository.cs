using Domain.Entities.Replicator;
using Replicator.Web.Console.DTOs.AppObject;

namespace Replicator.Web.Console.Abstractions.Infrastructure
{
    public interface IAppObjectWebRepository
    {
        Task<AppObjectDetailDto?> GetAppObjectDetailAsync(Guid objectId, CancellationToken cancellationToken);
        Task CreateAppObjectAsync(AppObject appObject, CancellationToken cancellationToken);
        Task DeleteAppObjectAsync(Guid objectId, CancellationToken cancellationToken);
    }
}
