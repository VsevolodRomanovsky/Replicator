using AutoMapper;
using Domain.Entities.Replicator;
using MediatR;
using Replicator.Common.Helpers.Authorization;
using Replicator.Contracts.Repositories.Replicator;

namespace Replicator.Handlers.Authorization.Command.AddNewUser;

public class RegisterUserCommandHandler(
    IMapper mapper,
    IAuthorizationRepository authorizationRepository)
    : IRequestHandler<RegisterUserCommand>
{
    public async Task Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = mapper.Map<ReplUser>(request);
        user.Password = PasswordHelper.HashPassword(request.Password);
        await  authorizationRepository.AddUserAsync(user, cancellationToken);
    }
}