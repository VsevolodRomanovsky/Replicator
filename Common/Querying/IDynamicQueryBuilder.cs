namespace Querying;

public interface IDynamicQueryBuilder
{
    DynamicQueryBuilder From(string? dbSetName);
    DynamicQueryBuilder Select(params string[]? fields);
    DynamicQueryBuilder Where(string fieldName, string operatorStr, object value);
    
    /// <summary>
    /// Применяет условие фильтрации, заданное в виде строки.
    /// Позволяет использовать сложные логические выражения.
    /// </summary>
    /// <param name="rawSqlCondition">Строка с условием (например, "Field1 > @0 AND (Field2.Contains(@1) OR Field3 == null)").</param>
    /// <param name="parameters">Параметры, соответствующие плейсхолдерам @0, @1 и т.д. в строке условия.</param>
    DynamicQueryBuilder Where(string rawSqlCondition, params object[] parameters);
    DynamicQueryBuilder Join(string navigationProperty);
    List<Dictionary<string, object?>> Execute();
    DynamicQueryBuilder Skip(int count);
    DynamicQueryBuilder Take(int count);
    IEnumerable<T> Execute<T>();
    DynamicQueryBuilder Insert(Dictionary<string, object?> data);
    DynamicQueryBuilder InsertOrUpdate(Dictionary<string, object?> data);
    int Count();
    /// <summary>
    /// Выполняет массовое обновление для записей, соответствующих построенному запросу (Where).
    /// </summary>
    Task<int> ExecuteUpdateAsync(Dictionary<string, object> setters, CancellationToken cancellationToken);
    IQueryable? GetQuery();
}