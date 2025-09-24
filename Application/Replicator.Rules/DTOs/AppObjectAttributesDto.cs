using AutoMapper;
using Domain.Entities.Replicator;
using Mappings;
using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.DTOs;

/// <summary>
/// DTO для передачи данных атрибута AppObject.
/// </summary>
public record AppObjectAttributesDto : IMapWith<AppObjectAttribute>, IAttributeDto
{
    public required string Code { get; init; }
    public string? Value { get; init; }
    public Guid ObjectId { get; init; }
   
    public void Mapping(Profile profile) => profile.CreateMap<AppObjectAttribute, AppObjectAttributesDto>();
}