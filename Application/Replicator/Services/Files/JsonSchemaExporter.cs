using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Replicator.Contracts.Services.Execution.Files;

namespace Replicator.Services.Files;

public class JsonSchemaExporter(ILogger<JsonSchemaExporter> logger) : IJsonSchemaExporter
{
    public async Task SaveSchemaAsync(
        IEntityType entityTypeMetadata, 
        Guid dataFileGuid, 
        string schemaFilePath, 
        Dictionary<string, string> aliasMap, 
        IEnumerable<string> dataKeys)
    {

        var schemaJson = GenerateJsonSchemaForEntityType(entityTypeMetadata, dataFileGuid, dataKeys, aliasMap);
        
        await File.WriteAllTextAsync(schemaFilePath, schemaJson);
        logger.LogInformation("Файл схемы успешно сохранен: {SchemaFilePath}", schemaFilePath);
    }

    /// <summary>
    /// Генерирует JSON-схему, основываясь на фактических ключах данных, а не на полной модели EF.
    /// </summary>
    private string GenerateJsonSchemaForEntityType(IEntityType entityTypeMetadata, Guid dataFileGuid, IEnumerable<string>  dataKeys, Dictionary<string, string> aliasMap)
    {
        // Создаем словарь свойств из EF-модели для быстрого доступа.
        var efProperties = entityTypeMetadata.GetProperties().ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

        var propertiesInfo = new List<Dictionary<string, object?>>();

        // Итерация по `dataKeys`
        foreach (var fieldName in dataKeys)
        {
            var fieldInfo = new Dictionary<string, object?>
            {
                ["FieldName"] = fieldName,
                ["Alias"] = aliasMap.GetValueOrDefault(fieldName)
            };
            // Если поле найдено в метаданных EF, берем из них подробную информацию.
            if (efProperties.TryGetValue(fieldName, out var property))
            {
                var underlyingType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                fieldInfo["DataType"] = underlyingType.FullName;
                fieldInfo["IsNullable"] = property.IsNullable;
                fieldInfo["MaxLength"] = property.GetMaxLength();
                fieldInfo["Precision"] = property.GetPrecision();
                fieldInfo["Scale"] = property.GetScale();
                fieldInfo["DefaultValue"] = property.GetDefaultValue();
            }
            propertiesInfo.Add(fieldInfo);
        }

        var schemaObject = new
        {
            Metadata = new
            {
                DataFileGuid = dataFileGuid
            },
            Data = propertiesInfo
        };

        return JsonConvert.SerializeObject(schemaObject, Formatting.Indented);
    }
}