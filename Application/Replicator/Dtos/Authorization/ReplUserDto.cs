using AutoMapper;
using Domain.Entities.Replicator;
using Mappings;

namespace Replicator.Dtos.Authorization;

public class ReplUserDto: IMapWith<ReplUser>
{
    public Guid Userid { get; set; }
    public string? Logonid { get; set; }
    public string? Password { get; set; }
    public string? Name { get; set; }
    public bool IsRunner { get; set; }
    public decimal Status { get; set; }
    public bool ChangePasswordOnLogon { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<ReplUser, ReplUserDto>();
}