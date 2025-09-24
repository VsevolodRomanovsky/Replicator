using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Replicator.Contracts.Helpers;
using Newtonsoft.Json;

namespace Replicator.Common.Helpers;

public class JsonImporter(ILogger<JsonImporter> logger): IJsonImporter
{
    public async IAsyncEnumerable<Dictionary<string, object?>> StreamAndRemapData(string dataFilePath, string schemaFilePath)
    {
        var aliasToFieldNameMap = CreateAliasMap(schemaFilePath);
        
        using var streamReader = new StreamReader(dataFilePath);
        await using var jsonReader = new JsonTextReader(streamReader);
        
        // Пропускаем все до начала массива "Data"
        while (await jsonReader.ReadAsync())
        {
            if (jsonReader.TokenType != JsonToken.PropertyName || jsonReader.Value?.ToString() != "Data") continue;
            await jsonReader.ReadAsync(); // Переходим на начало массива '['
            break;
        }
        
        if (jsonReader.TokenType != JsonToken.StartArray)
        {
            logger.LogError("Массив 'Data' не найден в потоке файла {DataFilePath}", dataFilePath);
            yield break;
        }
        
        // Читаем по одному объекту из массива
        while (await jsonReader.ReadAsync() && jsonReader.TokenType != JsonToken.EndArray)
        {
            if (jsonReader.TokenType != JsonToken.StartObject) continue;
            var jObject = await JObject.LoadAsync(jsonReader);
            var row = new Dictionary<string, object?>();
            foreach (var property in jObject.Properties())
            {
                if (aliasToFieldNameMap.TryGetValue(property.Name, out var fieldName))
                {
                    row[fieldName] = ConvertJToken(property.Value);
                }
            }
            yield return row;
        }
    }

    /// <summary>
    /// Вспомогательный метод для создания словаря [Псевдоним -> ИмяПоля].
    /// </summary>
    private Dictionary<string, string> CreateAliasMap(string schemaFilePath)
    {
        try
        {
            var schemaJson = File.ReadAllText(schemaFilePath);
            var schemaObject = JObject.Parse(schemaJson);
            var dataArray = schemaObject["Data"] as JArray;

            return dataArray?
                .Where(token => token["Alias"] != null && token["FieldName"] != null)
                .ToDictionary(
                    token => token["Alias"]!.ToString(),
                    token => token["FieldName"]!.ToString()
                ) ?? [];
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Не удалось прочитать или распарсить файл схемы {SchemaFilePath}", schemaFilePath);
            throw; // Критическая ошибка, без схемы продолжать нельзя
        }
    }
    
    /// <summary>
    /// Конвертирует JToken в подходящий C# тип.
    /// </summary>
    private object? ConvertJToken(JToken token)
    {
        return token.Type switch
        {
            JTokenType.Integer => token.ToObject<long?>(),
            JTokenType.Float => token.ToObject<decimal?>(),
            JTokenType.String => token.ToObject<string>(),
            JTokenType.Boolean => token.ToObject<bool?>(),
            JTokenType.Date => token.ToObject<DateTime?>(),
            JTokenType.Guid => token.ToObject<Guid?>(),
            JTokenType.Null => null,
            _ => token.ToString()
        };
    }

    public List<string> GetUniqueDepartmentIds(JObject jsonObject)
    {
        // 2. Get the "Data" array from the JSON object
        var dataArray = jsonObject["Data"] as JArray;
        if (dataArray == null)
            throw new Exception("Data array not found in JSON");

        // 3. Use a HashSet to store unique department IDs
        var departmentIds = new HashSet<string>();

        // 4. Process each item in the data array
        foreach (var dataItem in dataArray)
        {
            var jObject = dataItem as JObject;
            if (jObject == null) continue;
            
            // Check for "DepartamentId" or "DeptId"
            var value = jObject["DepartamentId"] ?? jObject["DeptId"];
            if (value == null) continue;
            var id = value.ToString();
            departmentIds.Add(id);
        }

        // 5. Return the list of unique department IDs
        return departmentIds.ToList();
    }
    
}