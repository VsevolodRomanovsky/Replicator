using AutoMapper;
using Domain.Models;
using Mappings;

namespace Replicator.Dtos.UserFunctions;

public class EncodedDeptIdDto: IMapWith<EncodedDeptId>
{
    public long DepartmentId { get; set; }
    public required string ExportCode { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<EncodedDeptId, EncodedDeptIdDto>();
}