using AutoMapper;
using Domain.Entities.Replicator;
using MediatR;
using Replicator.Common.Helpers.Authorization;
using Replicator.Contracts.Repositories.Replicator;

namespace Replicator.Handlers.Authorization.Command.UpdateUserPassword;

public class UpdateUserPasswordCommandHandler(IAuthorizationRepository authorizationRepository)
    : IRequestHandler<UpdateUserPasswordCommand>
{
    public async Task Handle(UpdateUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await authorizationRepository.GetUserByIdAsync(request.Userid, cancellationToken);
        if (user == null)
        {
            throw new Exception("User not found");
        }
        user.Password = PasswordHelper.HashPassword(request.Password);
        user.ChangePasswordOnLogon = false;
        await  authorizationRepository.UpdateUserPasswordAsync(user, cancellationToken);
    }
}