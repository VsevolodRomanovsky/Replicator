using Domain.Entities.Replicator;

namespace Replicator.Contracts.Repositories.Replicator;

public interface IAuthorizationRepository
{
    Task AddUserAsync(ReplUser user, CancellationToken cancellationToken);
    Task UpdateUserPasswordAsync(ReplUser user, CancellationToken cancellationToken);
    Task<ReplUser?> GetUserByCredentialsAsync(string logonId, string hashedPassword, CancellationToken cancellationToken);
    public Task<ReplUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
}