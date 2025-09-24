using MediatR;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Services;
using Replicator.Contracts.Services.Execution.Settings;
using Replicator.Contracts.Services.Mappers.SettingMappers;
using Replicator.Handlers.Settings.Queries;
using Replicator.Infrastructure;

namespace Replicator.Services.Mappers.Settings;

public class SettingMappingService(
    IMediator mediator,
    ISettingsMapper settingsMapper,
    ISettingContextFactory settingContextFactory)
    : ISettingMappingService
{
    public async Task<ISettingContext> GetSettingContextAsync(CancellationToken cancellationToken, string typeCode)
    {
        var settingResponse = await mediator.Send(new GetSettingsQuery { TypeCode = typeCode}, cancellationToken);
        var settings = settingsMapper.Map(settingResponse.Settings  ?? throw new NullReferenceException("Settings is null"), typeCode);
        return settingContextFactory.Create(settings);
    }
}