using Replicator.Contracts.Providers;
using Replicator.Infrastructure;
using Domain.Models.Settings;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Providers;

public class SettingContextProvider: ISettingContextProvider
{
    private ApplicationSettings _applicationSettings = new();
    
    public ISettingContext GetSettingContext()
    {
        return new SettingContext(_applicationSettings);
    }

    public void SetSettingContext(ISettingContext settingContext)
    {
        ArgumentNullException.ThrowIfNull(settingContext);

        var newSettings = settingContext.Settings;
        
        // Обновляем только те части настроек, которые пришли в новом контексте
        if (!string.IsNullOrEmpty(newSettings.Database.ConnSource))
        {
            _applicationSettings = _applicationSettings with { Database = newSettings.Database };
        }

        // Обновляем Folder, если ExpTemp не пустое
        if (!string.IsNullOrEmpty(newSettings.Folder.ExpTemp))
        {
            _applicationSettings = _applicationSettings with { Folder = newSettings.Folder };
        }
    }
}