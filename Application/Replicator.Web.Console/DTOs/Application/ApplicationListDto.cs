using AutoMapper;
using Mappings;

namespace Replicator.Web.Console.DTOs.Application;

public class ApplicationListDto: IMapWith<Domain.Entities.Replicator.Application>
{
    public Guid ApplicationId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.Application, ApplicationListDto>();
}