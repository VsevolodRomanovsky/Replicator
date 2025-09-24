using System.Text;
using System.Text.RegularExpressions;
using Application.Base.Factories.Contracts;
using Domain.Enums.DefAttributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using Querying;
using Replicator.Contracts.Services.Execution.EntityTypes;
using Replicator.Contracts.Services.Execution.Query;
using Replicator.Services.Query.Options;

namespace Replicator.Services.Query;

/// <summary>
/// Реализует логику выполнения запросов к динамическому DbContext.
/// Переключается между использованием DynamicQueryBuilder для простых запросов
/// и генерацией Raw SQL для сложных сценариев с текстовыми фильтрами.
/// </summary>
public class QueryExecutor(
    IDynamicQueryBuilderFactory<DynamicQueryBuilder> dynamicQueryBuilderFactory,
    IDynamicDbContextFactory dbContextFactory,
    IEntityTypeService entityTypeService,
    IFilterProcessor filterProcessor,
    ILogger<QueryExecutor> logger)
    : IQueryExecutor
{
    // DynamicQueryBuilderFactory оставлена, так как используется в `UpdateStampValuesAsync` и др.

    public IDynamicQueryBuilder CreateQueryBuilder(DbContext dbContext)
    {
        if (dbContext == null) throw new ArgumentNullException(nameof(dbContext));
        return dynamicQueryBuilderFactory.Create(dbContext);
    }
    
    #region Метод подсчета (GetCount)
    public int GetCount(QueryOptions options)
    {
        using var dbContext = dbContextFactory.CreateDbContext() ?? throw new InvalidOperationException("Не удалось создать DbContext.");
        
        var fullTableName = GetFullTableName(dbContext, options.TableSource);
        var (whereClause, parameters) = BuildWhereClause(options);
        
        var sqlBuilder = new StringBuilder($"SELECT COUNT(*) FROM {fullTableName}");
        if (!string.IsNullOrEmpty(whereClause))
        {
            sqlBuilder.Append($" WHERE {whereClause}");
        }
        
        var sql = sqlBuilder.ToString();
        logger.LogDebug("Выполнение Raw SQL Count: {Sql}", sql);
        
        var connection = dbContext.Database.GetDbConnection();
        try
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddRange(parameters.ToArray());
            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }
    #endregion

    #region Методы выборки данных (Execute)
    /// <summary>
    /// ОСНОВНОЙ метод для выборки данных.
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    public List<Dictionary<string, object?>> Execute(QueryOptions options)
    {
        using var dbContext = dbContextFactory.CreateDbContext() ?? throw new InvalidOperationException("Не удалось создать DbContext.");
        
        var fullTableName = GetFullTableName(dbContext, options.TableSource);
        var (whereClause, parameters) = BuildWhereClause(options);
        
        if (options.Columns == null || !options.Columns.Any())
            throw new ArgumentException("Для выполнения запроса Execute необходимо указать колонки.", nameof(options.Columns));
        
        var columnArray = options.Columns.ToArray();
        var columnsSql = string.Join(", ", columnArray.Select(c => $"\"{c}\""));
        
        var sqlBuilder = new StringBuilder($"SELECT {columnsSql} FROM {fullTableName}");
        if (!string.IsNullOrEmpty(whereClause))
        {
            sqlBuilder.Append($" WHERE {whereClause}");
        }
        
        sqlBuilder.Append($" ORDER BY \"{columnArray.First()}\" OFFSET {options.Skip} LIMIT {options.Take}");
        
        var sql = sqlBuilder.ToString();
        logger.LogInformation("Выполнение Raw SQL-запроса: {Sql}", sql);

        return ExecuteRawSqlAndReadResults(dbContext, sql, parameters);
    }
    #endregion
    
    #region Обновление данных (Update)

    // Этот метод использует DynamicQueryBuilder и остается как есть, т.к. не использует Raw SQL.
    public async Task<int> UpdateStampValuesAsync(
        IDynamicQueryBuilder queryBuilder, 
        string tableSource, 
        string dateFieldName, 
        DateTime runDate, 
        Dictionary<string, object> valuesToUpdate)
    {
        if (valuesToUpdate == null || !valuesToUpdate.Any()) return 0;

        logger.LogInformation("Запуск обновления полей для таблицы {TableSource} по фильтру {DateFieldName} > {RunDate}", tableSource, dateFieldName, runDate);
        var rowsAffected = await queryBuilder.From(tableSource)
            .Where(dateFieldName, ">", runDate.ToString("o"))
            .ExecuteUpdateAsync(valuesToUpdate, CancellationToken.None);
        logger.LogInformation("Обновление завершено. Затронуто строк: {RowsAffected}", rowsAffected);
        return rowsAffected;
    }
    
    #endregion
    
    #region Приватные хелперы

    /// <summary>
    /// Приватный хелпер для безопасной сборки WHERE-условия.
    /// Теперь принимает один объект опций.
    /// </summary>
    private (string whereClause, List<NpgsqlParameter> parameters) BuildWhereClause(QueryOptions options)
    {
        var mainClauses = new List<string>();
        var finalClauses = new List<string>();
        var parameters = new List<NpgsqlParameter>();
        
        var hasGenericFilter = !string.IsNullOrWhiteSpace(options.GenericFilter);
        var hasDateFilter = !string.IsNullOrWhiteSpace(options.DateFieldName) && options.RunDate > DateTime.MinValue;
        var hasDeptFilter = options.DepartmentIds != null && options.DepartmentIds.Any();
        
        var (processedGenericFilter, genericFilterParams) = filterProcessor.Process(options.GenericFilter, options.Context);
        
        switch (options.FilterApplyMethod)
        {
            case JoinApplyMethods.OverwriteDefault:
                if (hasGenericFilter) mainClauses.Add($"({options.GenericFilter})");
                break;
                
            case JoinApplyMethods.JoinWithDefault:
                if (hasDateFilter)
                {
                    mainClauses.Add($"\"{options.DateFieldName}\" > @{parameters.Count}");
                    parameters.Add(new NpgsqlParameter($"p{parameters.Count}", options.RunDate));
                }

                if (!string.IsNullOrWhiteSpace(processedGenericFilter))
                {
                    // Добавляем плейсхолдеры для параметров, заменяя их на p_N
                    var formattedFilter = Regex.Replace(processedGenericFilter, "@(\\d+)", m => $"@p{parameters.Count + int.Parse(m.Groups[1].Value)}");
                    mainClauses.Add($"({formattedFilter})");
                    // Добавляем сами параметры в общий список
                    parameters.AddRange(genericFilterParams.Select((p, i) => new NpgsqlParameter($"p{parameters.Count + i}", p)));
                }
                break;

            case JoinApplyMethods.UseDefault:
            default:
                if (hasDateFilter)
                {
                    var paramName = $"p{parameters.Count}";
                    mainClauses.Add($"\"{options.DateFieldName}\" > @{paramName}");
                    parameters.Add(new NpgsqlParameter(paramName, options.RunDate));
                }
                break;
        }
        
        if(mainClauses.Any())
        {
            finalClauses.Add($"({string.Join(" AND ", mainClauses)})");
        }
        
        if (hasDeptFilter)
        {
            var deptParamName = $"p{parameters.Count}";
            finalClauses.Add($"\"DepartamentId\" = ANY(@{deptParamName})"); 
            parameters.Add(new NpgsqlParameter(deptParamName, options.DepartmentIds));
        }

        return (string.Join(" AND ", finalClauses), parameters);
    }

  
    private string GetFullTableName(DbContext dbContext, string tableSource)
    {
        entityTypeService.Init(dbContext, tableSource);
        var schema = entityTypeService.Schema;
        var tableName = entityTypeService.EntityTypeMetadata?.GetTableName();
        if (string.IsNullOrEmpty(tableName)) throw new InvalidOperationException($"Не удалось найти имя таблицы для {tableSource}");
        return string.IsNullOrEmpty(schema) ? $"\"{tableName}\"" : $"\"{schema}\".\"{tableName}\"";
    }
    
    private List<Dictionary<string, object?>> ExecuteRawSqlAndReadResults(DbContext dbContext, string sql, List<NpgsqlParameter> parameters)
    {
        var result = new List<Dictionary<string, object?>>();
        var connection = dbContext.Database.GetDbConnection();
        try
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            if (parameters.Any()) command.Parameters.AddRange(parameters.ToArray());
            
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < reader.FieldCount; i++)
                {
                    var value = reader.GetValue(i);
                    var name = reader.GetName(i);
                    row[name] = value is DBNull ? null : value;
                }
                result.Add(row);
            }
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
        return result;
    }
    #endregion
}