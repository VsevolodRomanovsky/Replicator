using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using MediatR;
using Replicator.Common.Helpers.Authorization;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Dtos.Authorization;

namespace Replicator.Handlers.Authorization.Queries;

public class LoginUserQueryHandler(IAuthorizationRepository authorizationRepository, IMapper mapper)
    : IRequestHandler<LoginUserQuery, ReplUserDto>
{
    public async Task<ReplUserDto> Handle(LoginUserQuery request, CancellationToken cancellationToken)
    {
        var hashedPassword = PasswordHelper.HashPassword(request.Password);
        var entity = await authorizationRepository.GetUserByCredentialsAsync(request.LogonId, hashedPassword, cancellationToken);

        var user = mapper.Map<ReplUserDto>(entity);
        return user;
    }
}