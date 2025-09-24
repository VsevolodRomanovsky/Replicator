using Extensions;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Dtos.Export;

namespace Replicator.Services.Files;

public class PackageDistributor(ILogger<PackageDistributor> logger): IPackageDistributor
{
    public async Task DistributeAsync(ExportCompletionInfo info)
    {
        logger.LogInformation("Начало процесса архивации и распространения пакета.");
        
        var archiveFileNameWithExt = $"{info.AppGuid}-{info.SourceSiteCode}-{info.DestinationSiteCode}-{info.ExportTimestamp:yyyyMMddHHmmssfff}.zip";
        
        var archivePathInArchiveFolder = Path.Combine(info.ArchiveFolder, archiveFileNameWithExt);
        var archivePathInPendingFolder = Path.Combine(info.PendingFolder, archiveFileNameWithExt);
        
        if (!info.TempFolderForPackage.TryCreateArchive(archivePathInArchiveFolder, logger)) 
        {
            logger.LogError("Не удалось создать архив. Процесс распространения прерван.");
            return;
        }
        
        try
        {
            logger.LogInformation("Копирование архива в папку ожидания: {PendingPath}", archivePathInPendingFolder);
            await Task.Run(() => File.Copy(archivePathInArchiveFolder, archivePathInPendingFolder, true));
            logger.LogInformation("Архив успешно скопирован в {PendingFolder}.", info.PendingFolder);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Не удалось скопировать архив. Исходные файлы не будут удалены.");
            return;
        }

        CleanUpSourceDirectory(info.TempFolderForPackage);
    }
    
    /// <summary>
    /// Удаляет все файлы из указанной директории.
    /// </summary>
    private void CleanUpSourceDirectory(string directoryPath)
    {
        try
        {
            logger.LogInformation("Очистка временной директории: {SourcePath}", directoryPath);
            var files = Directory.GetFiles(directoryPath);
            foreach (var file in files)
            {
                File.Delete(file);
            }
            logger.LogInformation("Временная директория успешно очищена.");
        }
        catch (Exception ex)
        {
            // Эта ошибка некритична, так как основная работа выполнена, но ее нужно залогировать.
            logger.LogWarning(ex, "Не удалось полностью очистить временную директорию {SourcePath}. Возможно, потребуется ручная очистка.", directoryPath);
        }
    }
}