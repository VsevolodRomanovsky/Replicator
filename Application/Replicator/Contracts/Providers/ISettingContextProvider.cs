using Replicator.Infrastructure;

namespace Replicator.Contracts.Providers;

public interface ISettingContextProvider
{
    ISettingContext GetSettingContext();
    void SetSettingContext(ISettingContext settingContext);
}