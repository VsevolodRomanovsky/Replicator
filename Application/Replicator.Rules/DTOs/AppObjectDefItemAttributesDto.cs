using AutoMapper;
using Domain.Entities.Replicator;
using Mappings;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.DTOs;

/// <summary>
/// DTO для передачи данных атрибута AppObjectDefItemsAttribute.
/// </summary>
public record AppObjectDefItemAttributesDto : IMapWith<AppObjectDefItemAttribute>, IDefItemAttributeDto
{
    public required string Code { get; init; }
    public string? Value { get; init; }
    public Guid ObjectId { get; init; }
    public Guid AppObjDefId { get; init; }
    public Guid AppObjDefItemId { get; init; }
    public Guid AppObjDefItemAttrId { get; init; }
    
    public void Mapping(Profile profile) => profile.CreateMap<AppObjectDefItemAttribute, AppObjectDefItemAttributesDto>();
}