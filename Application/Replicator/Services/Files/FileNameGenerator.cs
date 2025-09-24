using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Dtos.Attributes;

namespace Replicator.Services.Files;

public class FileNameGenerator(ILogger<FileNameGenerator> logger): IFileNameGenerator
{
    public (string dataFile, string schemaFile) GenerateFileNames(PackageMetadataAttributesDto metadata, string tableSource,
        string tempFolder, DateTime lastRunDate)
    {
        // Формирование базового имени файла на основе метаданных и даты
        var fileName = $"{metadata.AppCode}-{metadata.AppObjectDefGuid}-{metadata.AppSiteCode}-{lastRunDate:yyyyMMddHHmmssfff}";

        // Формирование полных путей к файлам JSON и JSON Schema
        var dataFile = Path.Combine(tempFolder, $"{fileName}-data.json");
        var schemaFile = Path.Combine(tempFolder, $"{fileName}-schema.json");

        // Логирование для отладки
        logger.LogInformation("Наименование файла данных для таблицы {TableSource}: {DataFile}", tableSource, dataFile);
        logger.LogInformation("Наименование файла схемы для таблицы {TableSource}: {SchemaFile}", tableSource, schemaFile);

        return (dataFile, schemaFile);
    }
}