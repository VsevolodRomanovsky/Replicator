using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Contracts.Repositories.Replicator;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories;

public class AuthorizationRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : IAuthorizationRepository
{
    public async Task<ReplUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.ReplUsers.FindAsync([userId], cancellationToken);
    }

    public async Task AddUserAsync(ReplUser user, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.ReplUsers.Add(user);
        
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateUserPasswordAsync(ReplUser user, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await context.ReplUsers
            .Where(u => u.UserId == user.UserId)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.Password, user.Password)
                    .SetProperty(u => u.ChangePasswordOnLogon, user.ChangePasswordOnLogon),
                cancellationToken);
    }

    public async Task<ReplUser?> GetUserByCredentialsAsync(string logonid, string hashedPassword, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.ReplUsers
            .FirstOrDefaultAsync(u => u.LogonId.
                ToLower() == logonid.ToLower() && u.Password == hashedPassword, cancellationToken);
    }
}