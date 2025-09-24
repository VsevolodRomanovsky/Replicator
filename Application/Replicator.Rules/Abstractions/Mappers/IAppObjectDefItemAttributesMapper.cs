using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.Abstractions.Mappers;

public interface IAppObjectDefItemAttributesMapper
{
    AppObjectDefItemAttributes Map(IEnumerable<IDefItemAttributeDto> dtos); 
}