using Domain.Models.Settings;
using Replicator.Infrastructure;

namespace ReplicatorDatabase.Context;

public class SettingContext(ApplicationSettings settings) : ISettingContext
{
    public ApplicationSettings Settings { get; } = settings ?? throw new ArgumentNullException(nameof(settings));
}