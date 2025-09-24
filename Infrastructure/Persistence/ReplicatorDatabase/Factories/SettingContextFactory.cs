using Domain.Models;
using Domain.Models.Settings;
using Replicator.Contracts.Factories;
using Replicator.Infrastructure;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Factories;

public class SettingContextFactory: ISettingContextFactory
{
    public ISettingContext Create(ApplicationSettings settings)
    {
        return new SettingContext(settings);
    }
}