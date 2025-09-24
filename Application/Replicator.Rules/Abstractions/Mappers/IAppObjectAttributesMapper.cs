using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.Abstractions.Mappers;

public interface IAppObjectAttributesMapper
{
    AppObjectAttributes Map(IEnumerable<IAttributeDto> dtos);
}