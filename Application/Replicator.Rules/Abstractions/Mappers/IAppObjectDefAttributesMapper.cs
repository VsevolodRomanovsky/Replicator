using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.Abstractions.Mappers;

public interface IAppObjectDefAttributesMapper
{
    AppObjectDefAttributes Map(IEnumerable<IDefAttributeDto> dtos);
}