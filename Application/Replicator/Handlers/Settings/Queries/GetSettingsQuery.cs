using MediatR;
using Replicator.ViewModels.Setting;

namespace Replicator.Handlers.Settings.Queries;

public class GetSettingsQuery: IRequest<SettingViewModel>
{
    public required string TypeCode { get; set; }
}