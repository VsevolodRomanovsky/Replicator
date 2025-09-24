using System.IO.Compression;
using Microsoft.Extensions.Logging;

namespace Extensions
{
    public static class DirectoryArchiverExtensions
    {
        /// <summary>
        /// Создает zip-архив из содержимого указанной директории.
        /// </summary>
        /// <param name="sourceDirectoryPath">Путь к директории, которую нужно заархивировать.</param>
        /// <param name="fullArchivePath">Полный путь к создаваемому файлу архива (включая имя и расширение .zip).</param>
        /// <param name="logger">Инстанс логгера для записи процесса.</param>
        /// <returns>True, если архив успешно создан, иначе False.</returns>
        public static bool TryCreateArchive(this string sourceDirectoryPath, string fullArchivePath, ILogger logger)
        {
            if (!Directory.Exists(sourceDirectoryPath))
            {
                logger.LogError("Исходная директория для архивации не найдена: {SourcePath}", sourceDirectoryPath);
                return false;
            }

            try
            {
                // Убедимся, что целевая директория существует
                var destinationDirectory = Path.GetDirectoryName(fullArchivePath);
                if (destinationDirectory != null)
                {
                    Directory.CreateDirectory(destinationDirectory);
                }
                
                // Если архив уже существует, удаляем его, чтобы избежать ошибки
                if (File.Exists(fullArchivePath))
                {
                    logger.LogWarning("Архив {ArchivePath} уже существует. Он будет перезаписан.", fullArchivePath);
                    File.Delete(fullArchivePath);
                }
            
                logger.LogInformation("Создание архива: {ArchivePath}", fullArchivePath);
                ZipFile.CreateFromDirectory(sourceDirectoryPath, fullArchivePath, CompressionLevel.Optimal, false);
                logger.LogInformation("Архив успешно создан.");
                return true;
            }
            catch (IOException ex)
            {
                logger.LogCritical(ex, "Критическая ошибка при создании архива {ArchivePath}", fullArchivePath);
                return false;
            }
        }

        public static void UnzipToTempDir(this string zipFilePath, string tempDir)
        {
            if (string.IsNullOrWhiteSpace(zipFilePath))
                throw new ArgumentException("Zip file path cannot be null or empty.", nameof(zipFilePath));
            if (string.IsNullOrWhiteSpace(tempDir))
                throw new ArgumentException("Temporary directory cannot be null or empty.", nameof(tempDir));

            try
            {
                Directory.CreateDirectory(tempDir);
                ZipFile.ExtractToDirectory(zipFilePath, tempDir);
            }
            catch (IOException ex)
            {
                LogError($"An I/O error occurred while extracting zip file: {ex.Message}");
            }
        }

        private static void LogError(string message)
        {
            Console.WriteLine(message);
        }
    }
}
