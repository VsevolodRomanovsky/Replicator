using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Contracts.Repositories.Replicator;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories;

public class SettingsRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : ISettingsRepository
{
    public async Task<IEnumerable<Setting>> GetSettingsAsync(CancellationToken cancellationToken,
        string typeCode)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Settings
            .Join(context.SettingSections,
                s => s.SettingSectionId,
                s0 => s0.SettingSectionId,
                (s, s0) => new { Setting = s, SettingSection = s0 })
            .Join(context.SettingTypes,
                x => x.SettingSection.SettingTypeId,
                s1 => s1.SettingTypeId,
                (x, s1) => new { x.Setting, SettingType = s1 })
            .Where(x => x.SettingType.Typecode.ToLower() == typeCode)
            .Select(x => x.Setting)
            .ToListAsync(cancellationToken);
    }
}