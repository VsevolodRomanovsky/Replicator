using Replicator.Web.Console.DTOs.AppObjectDefItemAttributes;

namespace Replicator.Web.Console.Abstractions.Infrastructure
{
    public interface IAppObjectDefItemsAttributesWebRepository
    {
        Task<IEnumerable<AppObjectDefItemAttributesListDto>> GetAppObjectDefItemAttributesListByAppObjDefIdAsync(
        Guid appObjDefId,
        CancellationToken cancellationToken);

        Task<AppObjectDefItemAttributeDetailDto> GetAppObjectDefItemAttributeAsync(Guid appObjDefItemId,
            CancellationToken cancellationToken);
    }
}
