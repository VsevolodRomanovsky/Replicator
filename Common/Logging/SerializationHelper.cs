using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;

namespace Logging;

/// <summary>
/// Предоставляет универсальные, безопасные методы для сериализации объектов в JSON
/// для целей отладки и логирования, используя генераторы исходного кода.
/// </summary>
public static class SerializationHelper
{
    /// <summary>
    /// Сериализует предоставленный объект в форматированную JSON-строку,
    /// используя сгенерированный JsonSerializerContext.
    /// </summary>
    /// <typeparam name="T">Тип объекта для сериализации.</typeparam>
    /// <param name="data">Объект для сериализации.</param>
    /// <param name="context">Экземпляр сгенерированного JsonSerializerContext, который знает, как работать с типом T.</param>
    /// <param name="logger">Логгер для записи ошибок сериализации.</param>
    /// <returns>JSON-строка или null в случае ошибки.</returns>
    public static string? SerializeForDebug<T>(T data, JsonSerializerContext context, ILogger logger)
    {
        if (data == null)
        {
            return "null";
        }
        
        try
        {
            // 1. Пытаемся получить мета-информацию для типа T из предоставленного контекста.
            // Это самый надежный способ работы с генератором кода.
            if (context.GetTypeInfo(typeof(T)) is not JsonTypeInfo<T> typeInfo)
            {
                // Эта ошибка означает, что в классе-контексте (например, DebugJsonSerializerContext)
                // отсутствует атрибут [JsonSerializable(typeof(T))]
                throw new InvalidOperationException(
                    $"Не удалось найти сгенерированную мета-информацию для типа '{typeof(T).Name}'. " +
                    $"Убедитесь, что в {context.GetType().Name} есть атрибут [JsonSerializable(typeof({typeof(T).Name}))].");
            }

            // 2. Вызываем сериализацию, передавая точную, заранее сгенерированную информацию о типе.
            return JsonSerializer.Serialize(data, typeInfo);
        }
        catch (Exception ex)
        {
            // Если что-то пошло не так, мы логируем ошибку, но не "роняем" приложение.
            logger.LogError(ex, "Критическая ошибка при сериализации объекта типа {TypeName} для отладки.", typeof(T).Name);
            return $"[\"Ошибка сериализации: {ex.Message}\"]";
        }
    }
}