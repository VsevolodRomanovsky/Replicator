using Domain.Models.Settings;
using Replicator.Infrastructure;

namespace Replicator.Contracts.Factories;

public interface ISettingContextFactory
{
    ISettingContext Create(ApplicationSettings settings);
}