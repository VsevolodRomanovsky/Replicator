using Domain.Models.Settings;
using Replicator.Contracts.Dto;

namespace Replicator.Contracts.Services.Mappers.SettingMappers;

public interface ISettingsMapper
{
    ApplicationSettings Map(IEnumerable<ISettingDto>? dto, string typeCode);
}