using System.Text;
using System.Text.RegularExpressions;
using Replicator.Contracts.Services.Execution.Query;
using Replicator.Services.Query.Options;

namespace Replicator.Services.Query;

public partial class FilterProcessor : IFilterProcessor
{
    [GeneratedRegex(@"\?([a-zA-Z0-9\.]+)")]
    private static partial Regex VariableRegex();
    
    public (string ProcessedFilter, object[] Parameters) Process(string? genericFilter, ExportContext context)
    {
        if (string.IsNullOrWhiteSpace(genericFilter))
        {
            return (string.Empty, []);
        }
        
        var processedFilter = new StringBuilder();
        var parameters = new List<object>();
        var lastIndex = 0;

        foreach (Match match in VariableRegex().Matches(genericFilter))
        {
            // Добавляем текст, который был до найденной переменной
            processedFilter.Append(genericFilter.AsSpan(lastIndex, match.Index - lastIndex));
            
            var variableName = match.Groups[1].Value;
            if (context.TryGetVariable(variableName, out var value))
            {
                // Заменяем `?Variable.Name` на плейсхолдер `@<index>`
                processedFilter.Append($"@{parameters.Count}");
                parameters.Add(value!);
            }
            else
            {
                // Если переменная не найдена, вставляем NULL, чтобы избежать ошибок
                processedFilter.Append("NULL");
                // TODO: Логировать предупреждение
            }
            
            lastIndex = match.Index + match.Length;
        }
        
        // Добавляем оставшийся текст после последней переменной
        processedFilter.Append(genericFilter.AsSpan(lastIndex));
    
        return (processedFilter.ToString(), parameters.ToArray());
    }
}