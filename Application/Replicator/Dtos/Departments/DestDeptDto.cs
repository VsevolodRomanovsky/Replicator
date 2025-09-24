using AutoMapper;
using Domain.Models;
using Mappings;

namespace Replicator.Dtos.Departments;

public record DestDeptDto : IMapWith<DestDept>
{
    public long DeptId { get; set; }
    
    public void Mapping(Profile profile)
    {
        profile.CreateMap<DestDept, DestDeptDto>();
    }
}