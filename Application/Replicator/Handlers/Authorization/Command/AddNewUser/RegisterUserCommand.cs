using AutoMapper;
using Mappings;
using MediatR;

namespace Replicator.Handlers.Authorization.Command.AddNewUser;

public class RegisterUserCommand: IRequest, IMapCommandTo<Domain.Entities.Replicator.ReplUser>
{
    public decimal Userid { get; set; }
    public required string LogonId { get; set; }

    public required string  Password { get; set; }

    public string? Name { get; set; }
    
    public void Mapping(Profile profile) => profile.CreateMap<RegisterUserCommand, Domain.Entities.Replicator.ReplUser>();
}