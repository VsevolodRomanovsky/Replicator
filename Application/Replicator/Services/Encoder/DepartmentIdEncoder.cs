using Extensions;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution.Encoder;
using Replicator.Handlers.UserFunctions.Queries.EncodeDeptId;

namespace Replicator.Services.Encoder;

public class DepartmentIdEncoder(IMediator mediator, ILogger<DepartmentIdEncoder> logger) : IDepartmentIdEncoder
{
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    public async Task<List<Dictionary<string, object?>>> EncodeDepartmentIdAsync(List<Dictionary<string, object?>> data, string tableSource, IEntityType entityType,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Кодирование идентификаторов департаментов для таблицы: {TableSource}", tableSource);
        var encodedDeptIds = await GetEncodedDeptIds(tableSource, entityType, cancellationToken);
        return EncodeData(data, encodedDeptIds);
    }
    
    private async Task<Dictionary<long, string>?> GetEncodedDeptIds(string tableSource, IEntityType entityType, CancellationToken cancellationToken)
    {
        // Получаем все свойства сущности
        var properties = entityType.GetProperties().ToList();

        // Ищем подходящее поле, сначала 'DepartamentId', потом 'DeptId'
        var idPropertyName = properties.FirstOrDefault(p => p.Name.Equals("DepartamentId", StringComparison.OrdinalIgnoreCase))?.Name
                             ?? properties.FirstOrDefault(p => p.Name.Equals("DeptId", StringComparison.OrdinalIgnoreCase))?.Name;

        if (idPropertyName == null)
        {
            throw new InvalidOperationException($"Ни одна из колонок 'DepartamentId' или 'DeptId' не найдена в сущности {tableSource}.");
        }

        // Выполняем запрос с найденным именем
        var query = new GetEncodedDeptIdsQuery { TableName = tableSource, ColumnName = idPropertyName };
        var viewModel = await _mediator.Send(query, cancellationToken);
    
        return viewModel.EncodedDeptIds?.ToDictionary(x => x.DepartmentId, x => x.ExportCode);
    }
    
    /// <summary>
    /// Применяет кодирование к id департамента на основе полученного словаря.
    /// </summary>
    private List<Dictionary<string, object?>> EncodeData(List<Dictionary<string, object?>> data, Dictionary<long, string>? encodedDeptIds)
    {
        // Если словаря для кодирования нет, просто возвращаем исходные данные.
        if (encodedDeptIds == null || encodedDeptIds.Count == 0)
        {
            return data;
        }
        
        var encodedDataResults = new List<Dictionary<string, object?>>();
        foreach (var row in data)
        {
            try
            {
                encodedDataResults.Add(row.ToDictionary(
                    field => field.Key,
                    field => field.Value?.EncodeDepartmentId(encodedDeptIds, field.Key)));
            }
            catch (Exception ex)
            {
                // Логирование ошибки для конкретной строки, но не прерывание всего процесса
                logger.LogError("Ошибка при кодировании строки: {ExMessage}", ex.Message);
                // Добавить оригинальную строку, чтобы не терять данные
                encodedDataResults.Add(row);
            }
        }
        return encodedDataResults;
    }
}