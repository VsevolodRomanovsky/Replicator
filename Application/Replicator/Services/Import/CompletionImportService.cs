using Microsoft.Extensions.Logging;
using Replicator.Contracts.Providers;
using Replicator.Contracts.Services.Execution.Import;

namespace Replicator.Services.Import;

/// <summary>
/// Реализует логику завершения обработки пакета импорта.
/// Отвечает за перемещение архива и очистку временных файлов.
/// </summary>
public class CompletionImportService(ISettingContextProvider settingContextProvider, ILogger<CompletionImportService> logger) : ICompletionImportService
{

    /// <summary>
    /// Выполняет финальные операции для одного успешно обработанного пакета.
    /// </summary>
    public Task FinalizePackageProcessingAsync(string processedArchivePath, string packageTempFolder)
    {
        var settings = settingContextProvider.GetSettingContext().Settings;
        var archiveFileName = Path.GetFileName(processedArchivePath);
        
        // 1. Перемещаем обработанный архив из ImpPending в ImpArchive
        try
        {
            var archiveDestPath = Path.Combine(settings.Folder.ImpArchive, archiveFileName);
            
            // `File.Move` атомарно перемещает файл. Параметр `true` разрешает перезапись, если файл с таким именем уже существует.
            File.Move(processedArchivePath, archiveDestPath, true);
            
            logger.LogInformation("Обработанный архив '{Archive}' перемещен из Pending в '{ArchiveFolder}'", 
                archiveFileName, settings.Folder.ImpArchive);
        }
        catch (Exception ex)
        {
            // Эта ошибка некритична для уже завершенного импорта, но ее нужно залогировать.
            logger.LogWarning(ex, "Не удалось переместить обработанный архив {Archive}. Возможно, потребуется ручное перемещение.", 
                processedArchivePath);
        }
        
        // 2. Очищаем (удаляем) временную папку, созданную для этого пакета
        try
        {
            if (Directory.Exists(packageTempFolder))
            {
                Directory.Delete(packageTempFolder, true); // `true` рекурсивно удаляет все вложенные файлы и папки.
                logger.LogInformation("Временная папка пакета {TempFolder} успешно очищена.", packageTempFolder);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Не удалось полностью очистить временную папку пакета {TempFolder}. Возможно, потребуется ручная очистка.", packageTempFolder);
        }
        
        return Task.CompletedTask;
    }
}