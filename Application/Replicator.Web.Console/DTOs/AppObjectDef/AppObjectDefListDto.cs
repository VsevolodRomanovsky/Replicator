using AutoMapper;
using Mappings;

namespace Replicator.Web.Console.DTOs.AppObjectDef
{
    public class AppObjectDefListDto : IMapWith<Domain.Entities.Replicator.AppObjectDef>
    {
        public Guid AppObjDefId { get; set; }
        public required string Guid { get; set; }
        public string? Description { get; set; }

        public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.AppObjectDef, AppObjectDefListDto>();

    }
}
