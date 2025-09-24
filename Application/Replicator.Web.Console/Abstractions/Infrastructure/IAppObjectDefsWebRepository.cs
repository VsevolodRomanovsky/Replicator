using Domain.Entities.Replicator;
using Replicator.Web.Console.DTOs.AppObjectDef;

namespace Replicator.Web.Console.Abstractions.Infrastructure
{
    public interface IAppObjectDefsWebRepository
    {
        Task<AppObjectDefDetailDto?> GetAppObjectDefDetailAsync(Guid appobjdefid, CancellationToken cancellationToken);
        Task CreateAppObjectDefAsync(AppObjectDef appObjectDef, CancellationToken cancellationToken);
        Task DeleteAppObjectDefAsync(Guid appObjectDefId, CancellationToken cancellationToken);
    }
}
