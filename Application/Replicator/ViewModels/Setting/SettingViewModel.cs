using Replicator.Dtos.Settings;

namespace Replicator.ViewModels.Setting;

public record SettingViewModel
{
    public IEnumerable<SettingsDto>? Settings { get; init; }
}