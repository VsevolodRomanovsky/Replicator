using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Web.Console.DTOs.ObjectDetail
{
    public record DefItemAttributeDto(
        Guid ObjectId,
        string Code,
        string? Value,
        Guid AppObjDefItemId
    ) : IDefItemAttributeDto;
}
