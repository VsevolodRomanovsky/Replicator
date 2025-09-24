using Newtonsoft.Json;

namespace Replicator.Common.Helpers;

/// <summary>
/// Кастомный конвертер для Newtonsoft.Json, который сериализует decimal (или double)
/// как целое число, если его дробная часть равна нулю.
/// </summary>
public class TruncatingDecimalJsonConverter : JsonConverter
{
    // Этот конвертер будет работать и для decimal, и для double
    public override bool CanConvert(Type objectType)
    {
        return (objectType == typeof(decimal) || objectType == typeof(double));
    }
    
    public override bool CanRead => false;
    
    public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        throw new NotImplementedException();
    }
    
    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        if (value == null)
        {
            writer.WriteNull();
            return;
        }

        // Преобразуем значение в decimal для универсальной проверки
        var decValue = Convert.ToDecimal(value);

        // Проверяем, равна ли дробная часть нулю
        if (decValue % 1 == 0)
        {
            // Если да, записываем как целое число (long)
            writer.WriteValue(Convert.ToInt64(decValue));
        }
        else
        {
            // Если нет, записываем как есть
            writer.WriteValue(decValue);
        }
    }
}