using Replicator.Contracts.Services.Execution.Files.Json;
using Replicator.Dtos.Attributes;

namespace Replicator.Contracts.Services.Execution.Files;

public interface IJsonDataExporter
{
    //Task SaveDataAsync(IEnumerable<Dictionary<string, object?>> data, PackageMetadataAttributesDto metadata, string dataFilePath);
    
    /// <summary>
    /// Создает и инициализирует экземпляр для потоковой записи данных в файл.
    /// </summary>
    /// <returns>Экземпляр IPagedJsonWriter, готовый к записи страниц.</returns>
    Task<IPagedJsonWriter> CreatePagedWriterAsync(string dataFilePath, PackageMetadataAttributesDto metadata);
}