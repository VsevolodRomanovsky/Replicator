using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Web.Console.DTOs.ObjectDetail
{
    public record AttributeDto(Guid ObjectId, string Code, string? Value) : IAttributeDto
    {
    }

}
