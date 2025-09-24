using AutoMapper;
using Mappings;

namespace Replicator.Web.Console.DTOs.AppObjectDefAttributes;

public record AppObjectDefAttributeDto:  IMapWith<Domain.Entities.Replicator.AppObjectDefAttribute>
{
    public Guid AppObjDefAttrId { get; set; }
    public required string Code { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.AppObjectDefAttribute, AppObjectDefAttributeDto>();
}