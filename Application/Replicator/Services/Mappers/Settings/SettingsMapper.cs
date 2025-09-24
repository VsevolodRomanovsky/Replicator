using Domain.Enums.Settings;
using Domain.Models.Settings;
using Replicator.Contracts.Dto;
using Replicator.Contracts.Services.Mappers.SettingMappers;

namespace Replicator.Services.Mappers.Settings;

public class SettingsMapper : ISettingsMapper
{
    public ApplicationSettings Map(IEnumerable<ISettingDto>? dtos, string typeCode)
    {
        var settings = new ApplicationSettings();

        switch (typeCode)
        {
            case "dataconnections":
            {
                foreach (var dto in dtos!)
                {
                    if (Enum.TryParse<DatabaseSettingsCode>(dto.Code, true, out var settingCode))
                    {
                        settings = settings with
                        {
                            Database = UpdateDatabaseSettings(settings.Database, settingCode, dto.Value ?? string.Empty)
                        };
                    }
                }

                break;
            }
            case "workingfolders":
            {
                foreach (var dto in dtos!)
                {
                    if (Enum.TryParse<FolderSettingsCode>(dto.Code, true, out var settingCode))
                    {
                        settings = settings with
                        {
                            Folder = UpdateFoldersSettings(settings.Folder, settingCode, dto.Value ?? string.Empty)
                        };
                    }
                }

                break;
            }
        }

        return settings;
    }
    
    private static DatabaseSettings UpdateDatabaseSettings(DatabaseSettings dbSettings, DatabaseSettingsCode settingCode, string value)
    {
        return settingCode switch
        {
            DatabaseSettingsCode.ConnSource => dbSettings with { ConnSource = value },
            DatabaseSettingsCode.ConnDatabase => dbSettings with { ConnDatabase = value },
            DatabaseSettingsCode.ConnPort => dbSettings with { ConnPort = value },
            DatabaseSettingsCode.ConnUserId => dbSettings with { ConnUserId = value },
            DatabaseSettingsCode.ConnPassword => dbSettings with { ConnPassword = value },
            _ => dbSettings
        };
    }

    private FolderSettings UpdateFoldersSettings(FolderSettings folderSettings, FolderSettingsCode settingCode, string value)
    {
        return settingCode switch
        {
            FolderSettingsCode.ExpTemp => folderSettings with { ExpTemp = value },
            FolderSettingsCode.ExpPending => folderSettings with { ExpPending = value },
            FolderSettingsCode.ExpArchive => folderSettings with { ExpArchive = value },
            FolderSettingsCode.ImpTemp => folderSettings with { ImpTemp = value },
            FolderSettingsCode.ImpPending => folderSettings with { ImpPending = value },
            FolderSettingsCode.ImpArchive => folderSettings with { ImpArchive = value },
            _ => folderSettings
        };
    }
}