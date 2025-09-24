namespace Replicator.Contracts.Services.Execution.Settings;

public interface IDirectoryManager
{
    /// <summary>
    /// Создает основные папки, необходимые для процесса экспорта (Archive, Pending, Temp).
    /// </summary>
    void CreateExportFolders();
    
    /// <summary>
    /// Создает и возвращает путь к уникальной временной подпапке для конкретного пакета экспорта.
    /// </summary>
    /// <param name="subFolderName">Уникальный идентификатор для подпапки (например, код сайта-получателя).</param>
    /// <returns>Полный путь к созданной подпапке.</returns>
    string CreatePackageTempFolder(string subFolderName);
    
    /// <summary>
    /// Полностью очищает корневую временную папку экспорта, удаляя все файлы и подпапки.
    /// Вызывается при возникновении критической ошибки на верхнем уровне.
    /// </summary>
    void CleanRootTempFolder();
}