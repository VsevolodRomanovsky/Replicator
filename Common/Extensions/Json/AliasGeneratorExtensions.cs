using System.Collections.Concurrent;

namespace Extensions.Json;

public static class AliasGeneratorExtensions
{
    /// <summary>
    /// Создает словарь сопоставления оригинальных имен полей с короткими псевдонимами (A1, A2, ...).
    /// </summary>
    /// <param name="fieldNames">Коллекция оригинальных имен полей.</param>
    /// <returns>Словарь, где ключ - оригинальное имя, значение - псевдоним.</returns>
    ///
    public static Dictionary<string, string> GenerateAliases(this IEnumerable<string> fieldNames)
    {
        var aliasMap = new ConcurrentDictionary<string, string>();
        int counter = 0;
        
        // Parallel.ForEach для потенциально большого количества колонок
        Parallel.ForEach(fieldNames.Distinct(), fieldName =>
        {
            var alias = $"A{Interlocked.Increment(ref counter)}";
            aliasMap.TryAdd(fieldName, alias);
        });

        return new Dictionary<string, string>(aliasMap);
    }
}