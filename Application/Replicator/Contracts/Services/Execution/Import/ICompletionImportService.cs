namespace Replicator.Contracts.Services.Execution.Import;

/// <summary>
/// Определяет контракт для сервиса, который выполняет
/// завершающие действия после успешной обработки пакета импорта.
/// </summary>
public interface ICompletionImportService
{
    /// <summary>
    /// Финализирует обработку одного пакета: перемещает ZIP-архив в папку Archive
    /// и удаляет временную папку с распакованными файлами.
    /// </summary>
    /// <param name="processedArchivePath">Полный путь к обработанному ZIP-архиву в папке Pending.</param>
    /// <param name="packageTempFolder">Полный путь к временной папке, созданной для этого пакета.</param>
    Task FinalizePackageProcessingAsync(string processedArchivePath, string packageTempFolder);
}