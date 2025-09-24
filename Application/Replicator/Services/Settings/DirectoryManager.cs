using Domain.Models.Settings;
using Microsoft.Extensions.Logging;
using Replicator.Common.Helpers;
using Replicator.Contracts.Providers;
using Replicator.Contracts.Services.Execution.Settings;

namespace Replicator.Services.Settings;

public class DirectoryManager(ISettingContextProvider settingContextProvider, ILogger<DirectoryManager> logger) : IDirectoryManager
{
    private readonly FolderSettings _folderSettings = settingContextProvider.GetSettingContext().Settings.Folder;
    /// <summary>
    /// Создает основные папки, необходимые для процесса экспорта (Archive, Pending, Temp).
    /// </summary>
    public void CreateExportFolders()
    {
        logger.LogInformation("Проверка и создание базовых папок для экспорта...");
        DirectoryWorker.CreateFolder(_folderSettings.ExpArchive);
        DirectoryWorker.CreateFolder(_folderSettings.ExpPending);
        DirectoryWorker.CreateFolder(_folderSettings.ExpTemp);
    }

    public string CreatePackageTempFolder(string subFolderName)
    {
        if (string.IsNullOrWhiteSpace(subFolderName))
        {
            throw new ArgumentException("Имя подпапки не может быть пустым.", nameof(subFolderName));
        }

        var packageTempPath = Path.Combine(_folderSettings.ExpTemp, subFolderName);
        
        logger.LogInformation("Создание уникальной временной папки для пакета: {Path}", packageTempPath);
        DirectoryWorker.CreateFolder(packageTempPath);
        
        return packageTempPath;
    }

    public void CleanRootTempFolder()
    {
        var rootTempFolder = _folderSettings.ExpTemp;

        if (!Directory.Exists(rootTempFolder)) return;
        logger.LogWarning("ПОЛНАЯ ОЧИСТКА корневой временной папки: {TempFolder}", rootTempFolder);
        try
        {
            var directory = new DirectoryInfo(rootTempFolder);
            foreach (var file in directory.GetFiles())
            {
                file.Delete(); 
            }
            foreach (var subDirectory in directory.GetDirectories())
            {
                subDirectory.Delete(true);
            }
            logger.LogInformation("Корневая временная папка успешно очищена.");
        }
        catch(Exception ex)
        {
            logger.LogCritical(ex, "Не удалось полностью очистить корневую временную папку {Path}", rootTempFolder);
        }
    }
}