using Domain.Models.Settings;

namespace Replicator.Infrastructure;

public interface ISettingContext
{
    public ApplicationSettings Settings { get; }
}