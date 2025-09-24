using AutoMapper;
using Domain.Entities.Replicator;
using Mappings;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.DTOs;

/// <summary>
/// DTO для передачи данных атрибута AppObjectDef.
/// </summary>
public record AppObjectDefAttributesDto: IMapWith<AppObjectDefAttribute>, IDefAttributeDto
{
    public required string Code { get; init; }
    public string? Value { get; init; }
    public Guid ObjectId { get; init; }

    public void Mapping(Profile profile) => profile.CreateMap<AppObjectDefAttribute, AppObjectDefAttributesDto>();
}