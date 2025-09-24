using MediatR;
using Replicator.Dtos.Authorization;

namespace Replicator.Handlers.Authorization.Queries;

public class LoginUserQuery: IRequest<ReplUserDto>
{
    public required string LogonId { get; set; }
    public required string Password { get; set; }
}