using AutoMapper;
using MediatR;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Dtos.Settings;
using Replicator.ViewModels.Setting;

namespace Replicator.Handlers.Settings.Queries;

public class GetSettingsQueryHandler(IMapper mapper, ISettingsRepository settingsRepository)
    : IRequestHandler<GetSettingsQuery, SettingViewModel>
{
    public async Task<SettingViewModel> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
    {
        var entities = await settingsRepository.GetSettingsAsync(cancellationToken, request.TypeCode);
        var dtos = mapper.Map<IEnumerable<SettingsDto>>(entities);
        
        return new SettingViewModel { Settings = dtos };
    }
}