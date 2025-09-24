using AutoMapper;
using Mappings;

namespace Replicator.Web.Console.DTOs.AppObject
{
    public class AppObjectListDto : IMapWith<Domain.Entities.Replicator.AppObject>
    {
        public Guid ObjectId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        public void Mapping(Profile profile) => profile.CreateMap<Domain.Entities.Replicator.AppObject, AppObjectListDto>();
    }
}
