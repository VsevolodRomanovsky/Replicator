using AutoMapper;
using Mappings;
using Replicator.Web.Console.Common;

namespace Replicator.Web.Console.DTOs.ObjectTree;

public record ObjectTreeDto : IMapWith<Domain.Entities.Replicator.ObjectTree>
{
    public Guid Key { get; init; }
    public Guid ObjectTreeId { get; init; }
    public Guid? ObjectId { get; set; } 
    public Guid? ParentId { get; init; }
    public string? Title { get; init; }
    public int? RefObject { get; init; }
    public int? RefObjectType { get; init; }
    
  
    public void Mapping(Profile profile)
    {
        profile.CreateMap<Domain.Entities.Replicator.ObjectTree, ObjectTreeDto>()
            .ForMember(dest => dest.ObjectTreeId, opt => opt.MapFrom(src => src.ObjectTreeId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Label))
            .ForMember(dest => dest.Key, opt => opt.MapFrom<ObjectTreeKeyResolver>())
            .AfterMap((src, dest) => { dest.ObjectId ??= dest.ObjectTreeId; });
    }
}