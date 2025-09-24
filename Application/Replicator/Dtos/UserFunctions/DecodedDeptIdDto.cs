using AutoMapper;
using Domain.Models;
using Mappings;

namespace Replicator.Dtos.UserFunctions;

public class DecodedDeptIdDto: IMapWith<DecodedDeptId>
{
    public long DepartmentId { get; set; }
    public required string EncodedDepartmentId { get; set; }
    public void Mapping(Profile profile) => profile.CreateMap<DecodedDeptId, DecodedDeptIdDto>();
}