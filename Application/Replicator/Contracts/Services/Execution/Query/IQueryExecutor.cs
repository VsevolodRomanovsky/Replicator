using Domain.Enums.DefAttributes;
using Microsoft.EntityFrameworkCore;
using Querying;
using Replicator.Services.Query.Options;

namespace Replicator.Contracts.Services.Execution.Query;

public interface IQueryExecutor
{
    public IDynamicQueryBuilder CreateQueryBuilder(DbContext dbContext);
   
   
    /// <summary>
    /// Выполняет запрос на подсчет количества записей на основе предоставленных опций.
    /// </summary>
    int GetCount(QueryOptions options);
    
    /// <summary>
    /// Выполняет запрос на выборку данных с проекцией и пагинацией на основе предоставленных опций.
    /// </summary>
    List<Dictionary<string, object?>> Execute(QueryOptions options);
    
   
    Task<int> UpdateStampValuesAsync(
        IDynamicQueryBuilder? queryBuilder,
        string tableSource,
        string dateFieldName,
        DateTime runDate,
        Dictionary<string, object> valuesToUpdate);
}