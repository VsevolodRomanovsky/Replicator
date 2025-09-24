using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Web.Console.DTOs.ObjectDetail
{
    public record DefAttributeDto(Guid ObjectId, string Code, string? Value) : IDefAttributeDto;

}
