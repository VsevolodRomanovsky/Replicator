using System.Globalization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Replicator.Contracts.Validators;

namespace Replicator.Common.Validators;

public class ImportValidator : IImportValidator
{
    private readonly ILogger<ImportValidator> _logger;
    private readonly List<FieldDefinition> _fieldDefinitions;

    public ImportValidator(ILogger<ImportValidator> logger, string schemaFilePath)
    {
        _logger = logger;
        // Read and parse the schema file
        var schemaJson = File.ReadAllText(schemaFilePath);
        var schemaObject = JObject.Parse(schemaJson);
        var dataArray = schemaObject["Data"] as JArray ?? throw new Exception("Schema 'Data' array not found.");

        _fieldDefinitions = dataArray.Select(field => new FieldDefinition
        {
            FieldName = field["FieldName"]?.ToString() ?? throw new Exception("FieldName is missing in schema."),
            DataType = field["DataType"]?.ToString() ?? throw new Exception("DataType is missing in schema."),
            IsNullable = field["IsNullable"]?.ToObject<bool>() ?? throw new Exception("IsNullable is missing in schema."),
            MaxLength = field["MaxLength"]?.ToObject<int?>(),
            DefaultValue = field["DefaultValue"] is JValue v
                           && v.Type != JTokenType.Null
                           && v.Type != JTokenType.Undefined
                           && !(v.Type == JTokenType.String && string.IsNullOrWhiteSpace(v.ToString(CultureInfo.InvariantCulture)))
                           ? v.Value
                           : null
        }).ToList();
    }

    public List<Dictionary<string, object?>> ValidateAndPrepareData(List<Dictionary<string, object?>> data)
    {
        var result = new List<Dictionary<string, object?>>();

        foreach (var item in data)
        {
            var preparedItem = new Dictionary<string, object?>();

            foreach (var field in _fieldDefinitions)
            {
                if (item.TryGetValue(field.FieldName, out var value))
                {
                    // Проверка предоставленного значения
                    if (!ValidateField(field, value))
                    {
                        if (field.FieldName is "DepartamentId" or "DeptId")
                        {
                            preparedItem[field.FieldName] = value;
                            break;
                        }
                        // Log error and skip this record (or throw an exception based on your needs)
                        _logger.LogError("Validation failed for field '{FieldFieldName}' in item.", field.FieldName);
                        //goto NextItem; // Skip to next item
                    }
                    
                    // Преобразуем DateTime с Kind=UTC в DateTime с Kind=Unspecified
                    if (value is DateTime { Kind: DateTimeKind.Utc } dt)
                    {
                        // DateTime. SpecifyKind создает НОВЫЙ объект DateTime с теми же тиками, но с другим Kind.
                        preparedItem[field.FieldName] = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);
                    }
                    else
                    {
                        preparedItem[field.FieldName] = value;
                    }
                }
                else
                {
                    // Поле отсутствует; используется значение по умолчанию
                    preparedItem[field.FieldName] = GetDefaultValue(field);
                }
            }

            result.Add(preparedItem);
            //NextItem: continue;
        }

        return result;
    }

    private bool ValidateField(FieldDefinition field, object? value)
    {
        //Проверка допустимости значений NULL
        if (value == null)
        {
            if (!field.IsNullable)
            {
                _logger.LogError("Field '{FieldFieldName}' cannot be null.", field.FieldName);
                return false;
            }
            return true; // Null разрешен
        }

        // Проверка типа данных
        if (!IsTypeMatch(field.DataType, value))
        {
            _logger.LogError("Field '{FieldFieldName}' has incorrect type. Expected: {FieldDataType}, Got: {Type}", field.FieldName, field.DataType, value.GetType());
            return false;
        }

        // Проверка максимальной длины строк
        if (field.DataType == "System.String" && value is string strValue && field.MaxLength.HasValue)
        {
            if (strValue.Length > field.MaxLength.Value)
            {
                _logger.LogError("Field '{FieldFieldName}' exceeds max length of {FieldMaxLength}.", field.FieldName, field.MaxLength.Value);
                return false;
            }
        }

        return true;
    }

    private object? GetDefaultValue(FieldDefinition field)
    {
        if (field.DefaultValue == null)
        {
            return field.IsNullable ? null : GetTypeDefault(field.DataType);
        }

        try
        {
            return field.DataType switch
            {
                "System.String" => field.DefaultValue.ToString(),
                "System.Int64" =>  Convert.ToInt64(field.DefaultValue),
                "System.Decimal" => Convert.ToDecimal(field.DefaultValue),
                "System.DateTime" => DateTime.Parse(field.DefaultValue.ToString() ?? string.Empty),
                _ => throw new NotSupportedException($"Unsupported default value type for {field.DataType}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError("Error converting default value for '{FieldFieldName}': {ExMessage}", field.FieldName, ex.Message);
            return GetTypeDefault(field.DataType); // Возврат к типу по умолчанию
        }
    }

    private object? GetTypeDefault(string dataType)
    {
        return dataType switch
        {
            "System.String" => null,
            "System.Decimal" => 0.0m,
            "System.DateTime" => DateTime.MinValue,
            _ => null
        };
    }

    private bool IsTypeMatch(string dataType, object value)
    {
        return dataType switch
        {
            "System.String" => value is string,
            "System.Decimal" => value is decimal || value is long || value is double || value is float || value is int,
            "System.Int64" => value is int || value is long || value is decimal,
            "System.DateTime" => value is DateTime,
            _ => false
        };
    }
}

public class FieldDefinition
{
    public string FieldName { get; init; } = string.Empty;
    public string DataType { get; init; } = string.Empty;
    public bool IsNullable { get; init; }
    public int? MaxLength { get; init; }
    public object? DefaultValue { get; init; }
}