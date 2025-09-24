using AutoMapper;
using Mappings;
using MediatR;

namespace Replicator.Handlers.Authorization.Command.UpdateUserPassword;

public class UpdateUserPasswordCommand: IRequest, IMapCommandTo<Domain.Entities.Replicator.ReplUser>
{
    public Guid Userid { get; set; }
    public required string  Password { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<UpdateUserPasswordCommand, Domain.Entities.Replicator.ReplUser>();
}