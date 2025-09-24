using AutoMapper;
using Mappings;

namespace Replicator.Web.Console.DTOs.AppObject;

public record AppObjectDto: IMapWith<Domain.Entities.Replicator.AppObject>
{
    public Guid ObjectId { get; set; }
    public required string Name { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.AppObject, AppObjectDto>();
}