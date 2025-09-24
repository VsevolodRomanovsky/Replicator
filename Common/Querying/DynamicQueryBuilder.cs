using System.Diagnostics;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Query;


namespace Querying;

public class DynamicQueryBuilder(DbContext dbContext, ILogger<DynamicQueryBuilder> logger) : IDynamicQueryBuilder
{
    private IQueryable? _query;
    private Type? _entityType;
    private ParameterExpression? _parameter;

    public DynamicQueryBuilder From(string? dbSetName)
    {
        var dbSetProperty = dbContext.GetType().GetProperty(dbSetName ?? throw new ArgumentNullException(nameof(dbSetName)));
        if (dbSetProperty == null)
            throw new InvalidOperationException($"DbSet '{dbSetName}' not found on DbContext.");

        _query = (IQueryable)dbSetProperty.GetValue(dbContext)!;
        _entityType = _query.ElementType;
        _parameter = Expression.Parameter(_entityType, "x");
        return this;
    }

    public DynamicQueryBuilder Select(params string[]? fields)
    {
        if (fields == null || fields.Length == 0)
        {
            // SELECT *
            return this;
        }

        var bindings = fields.Select(fieldName =>
        {
            var propertyInfo = _entityType?.GetProperty(fieldName);
            if (propertyInfo == null)
                throw new InvalidOperationException($"Property '{fieldName}' does not exist on type '{_entityType?.Name}'.");

            var propertyAccess = Expression.Property(_parameter, propertyInfo);
            return Expression.Bind(propertyInfo, propertyAccess);
        }).ToList();

        if (_entityType == null) return this;
        var newExpression = Expression.MemberInit(Expression.New(_entityType), bindings);
        if (_parameter == null) return this;
        var selector = Expression.Lambda(newExpression, _parameter);

        _query = _query?.Provider.CreateQuery(
            Expression.Call(
                typeof(Queryable),
                "Select",
                [_entityType, _entityType],
                _query.Expression,
                Expression.Quote(selector)
            ));
        Console.WriteLine($"Сгенерован запрос: {_query.ToQueryString()}");
        return this;
    }
    
    private static object ConvertValue(object? value, Type targetType)
    {
        if (value == null)
        {
            if (!targetType.IsClass && Nullable.GetUnderlyingType(targetType) == null)
                throw new ArgumentException($"Cannot assign null to non-nullable type '{targetType.Name}'.");
            return null!;
        }

        var sourceType = value.GetType();
        if (sourceType == targetType || targetType.IsAssignableFrom(sourceType))
            return value;

        // Handle string conversions
        if (sourceType == typeof(string) && value is string stringValue)
        {
            if (targetType == typeof(DateTime) || targetType == typeof(DateTime?))
                return DateTime.Parse(stringValue);
            if (targetType == typeof(int) || targetType == typeof(int?))
                return int.Parse(stringValue);
            if (targetType == typeof(long) || targetType == typeof(long?))
                return long.Parse(stringValue);
            if (targetType == typeof(double) || targetType == typeof(double?))
                return double.Parse(stringValue);
            if (targetType == typeof(bool) || targetType == typeof(bool?))
                return bool.Parse(stringValue);
            if (targetType == typeof(string))
                return stringValue;
        }

        // Handle numeric conversions (e.g., int to long)
        if (sourceType == typeof(int))
        {
            if (targetType == typeof(long) || targetType == typeof(long?))
                return (long)(int)value;
            if (targetType == typeof(double) || targetType == typeof(double?))
                return (double)(int)value;
        }

        // Add more conversions as needed
        throw new ArgumentException($"Unsupported conversion from '{sourceType.Name}' to '{targetType.Name}'.");
    }

    public DynamicQueryBuilder Where(string fieldName, string operatorStr, object value)
    {
        var property = _entityType?.GetProperty(fieldName);
        if (property == null)
            throw new InvalidOperationException($"Property '{fieldName}' does not exist on type '{_entityType?.Name}'.");

        var left = Expression.Property(_parameter, property);
        
        object convertedValue;
        try
        {
            convertedValue = ConvertValue(value, property.PropertyType);
        }
        catch (Exception ex)
        {
            throw new ArgumentException($"Failed to convert value '{value}' to type '{property.PropertyType.Name}' for property '{fieldName}'.", nameof(value), ex);
        }
        
        var right = Expression.Constant(convertedValue, property.PropertyType);

        Expression binaryExpression = operatorStr switch
        {
            "==" or "=" => Expression.Equal(left, right),
            "!=" => Expression.NotEqual(left, right),
            ">" => Expression.GreaterThan(left, right),
            ">=" => Expression.GreaterThanOrEqual(left, right),
            "<" => Expression.LessThan(left, right),
            "<=" => Expression.LessThanOrEqual(left, right),
            "Contains" => Expression.Call(left,
                typeof(string).GetMethod("Contains", [typeof(string)]) ?? throw new InvalidOperationException(),
                right),
            _ => throw new NotSupportedException($"Operator '{operatorStr}' is not supported.")
        };

        if (_parameter == null) return this;
        var predicate = Expression.Lambda(binaryExpression, _parameter);

        if (_entityType != null)
            _query = _query?.Provider.CreateQuery(
                Expression.Call(
                    typeof(Queryable),
                    "Where",
                    [_entityType],
                    _query.Expression,
                    Expression.Quote(predicate)
                ));

        return this;
    }

    public DynamicQueryBuilder Where(string rawSqlCondition, params object[] parameters)
    {
        if (string.IsNullOrWhiteSpace(rawSqlCondition))
        {
            return this;
        }

        if (_query == null)
        {
            throw new InvalidOperationException("Запрос не инициализирован. Вызовите метод From() перед вызовом Where().");
        }
        
        try
        {
            // Используем метод-расширение Where из System.Linq.Dynamic.Core.
            // Он парсит строку, создает Expression Tree и применяет его к IQueryable.
            // Параметры @0, @1 и т.д. в строке автоматически заменяются значениями из массива `parameters`.
            // Это БЕЗОПАСНО и защищает от SQL-инъекций.
            _query = _query.Where(rawSqlCondition, parameters);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при парсинге или применении динамического Where-условия: {Condition}", rawSqlCondition);
            throw; // Пробрасываем исключение, чтобы вызывающий код знал о проблеме
        }

        return this;
    }

    public IQueryable? GetQuery()
    {
        return _query;
    }
    
    public DynamicQueryBuilder Join(string navigationProperty)
    {
        var navigationPropertyInfo = _entityType?.GetProperty(navigationProperty);
        if (navigationPropertyInfo == null)
            throw new InvalidOperationException($"Navigation property '{navigationProperty}' does not exist on type '{_entityType?.Name}'.");

        var targetEntityType = navigationPropertyInfo.PropertyType.IsGenericType
            ? navigationPropertyInfo.PropertyType.GetGenericArguments()[0]
            : navigationPropertyInfo.PropertyType;

        //var targetParameter = Expression.Parameter(targetEntityType, "y");

        if (_parameter == null) return this;
        var lambda = Expression.Lambda(
            Expression.Property(_parameter, navigationPropertyInfo),
            _parameter
        );

        if (_entityType != null)
            _query = _query?.Provider.CreateQuery(
                Expression.Call(
                    typeof(EntityFrameworkQueryableExtensions),
                    "Include",
                    [_entityType, targetEntityType],
                    _query.Expression,
                    Expression.Quote(lambda)
                ));

        return this;
    }

    public IEnumerable<T> Execute<T>()
    {
        return (_query ?? throw new InvalidOperationException("Object  IQueryable is null")).Cast<T>().ToList();
    }
    
    public List<Dictionary<string, object?>> Execute()
    {
        try
        {
            var res = _query?.Cast<object>().ToList();
            
            if (_entityType == null)
            {
                throw new InvalidOperationException("Entity type is not initialized. Call From() first.");
            }
            
            // Получаем метаданные сущности из модели DbContext.
            // Это самый надежный источник информации о структуре таблицы.
            var entityTypeMetadata = dbContext.Model.FindEntityType(_entityType);
            if (entityTypeMetadata == null)
            {
                throw new InvalidOperationException($"Could not find metadata for type '{_entityType.Name}' in the DbContext model.");
            }
            
            // Получаем список только СКАЛЯРНЫХ свойств (т.е. Колонок таблицы).
            // Этот метод целенаправленно ИГНОРИРУЕТ навигационные свойства.
            var scalarProperties = entityTypeMetadata.GetProperties().ToList();
            
            return (res ?? throw new InvalidOperationException("Query result is null.")).Select(item =>
                // Для каждого объекта из результата запроса создаем словарь,
                // перебирая только скалярные свойства.
                scalarProperties.ToDictionary(
                    propertyInfo => propertyInfo.Name,
                    propertyInfo => propertyInfo.PropertyInfo?.GetValue(item) // Получаем значение через PropertyInfo
                )
            ).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
           throw;
        }
    }
    
    public DynamicQueryBuilder Skip(int count)
    {
        if (_entityType == null) return this;
        _query = _query?.Provider.CreateQuery(
            Expression.Call(
                typeof(Queryable),
                "Skip",
                [_entityType],
                _query.Expression,
                Expression.Constant(count)
            ));
        return this;
    }
    
    public DynamicQueryBuilder Take(int count)
    {
        if (_entityType == null) return this;
        _query = _query?.Provider.CreateQuery(
            Expression.Call(
                typeof(Queryable),
                "Take",
                [_entityType],
                _query.Expression,
                Expression.Constant(count)
            ));
        return this;
    }    
    
    public DynamicQueryBuilder Insert(Dictionary<string, object?> data)
    {
        if (_entityType == null)
            throw new InvalidOperationException("Call From() before Insert().");

        var entity = Activator.CreateInstance(_entityType);
        foreach (var kvp in data)
        {
            var property = _entityType.GetProperty(kvp.Key);
            if (property != null)
            {
                property.SetValue(entity, kvp.Value);
            }
        }

        dbContext.Add(entity!);
        dbContext.SaveChanges();

        return this;
    }
    
    public void Update(object id, Dictionary<string, object?> data)
    {
        if (_entityType == null)
            throw new InvalidOperationException("Call From() before Update().");

        var primaryKeyProperty = _entityType.GetProperties().FirstOrDefault(p => p.IsDefined(typeof(System.ComponentModel.DataAnnotations.KeyAttribute), true));

        if (primaryKeyProperty == null)
            throw new InvalidOperationException($"No primary key found for {_entityType.Name}");


        var entity = dbContext.Find(_entityType, id);


        if (entity == null)
            throw new InvalidOperationException($"Entity not found with ID: {id}");

        foreach (var kvp in data)
        {
            var property = _entityType.GetProperty(kvp.Key);
            if (property != null)
            {
                property.SetValue(entity, kvp.Value);
            }
        }


        dbContext.SaveChanges();
    }


    public void Delete(object id)
    {
        if (_entityType == null)
            throw new InvalidOperationException("Вызовите From() перед Delete().");

        var primaryKeyProperty = _entityType.GetProperties()
            .FirstOrDefault(p => p.IsDefined(typeof(System.ComponentModel.DataAnnotations.KeyAttribute), true));
        if (primaryKeyProperty == null)
            throw new InvalidOperationException($"Не определен первичный ключ для {_entityType.Name}");

        var entity = dbContext.Find(_entityType, id);

        if (entity == null)
            throw new InvalidOperationException($"Объект с идентификатором {id} не найден");

        dbContext.Remove(entity);
        dbContext.SaveChanges();
    }
    
    public DynamicQueryBuilder InsertOrUpdate(Dictionary<string, object?> data)
    {
        if (_entityType == null)
            throw new InvalidOperationException("Call From() before InsertOrUpdate().");

        // Use EF Core model metadata to get primary key properties
        var entityTypeModel = dbContext.Model.FindEntityType(_entityType);
        if (entityTypeModel == null)
            throw new InvalidOperationException($"Тип сущности '{{_entityType.Name}}' не найден в модели.");

        var primaryKey = entityTypeModel.FindPrimaryKey();
        if (primaryKey == null)
            throw new InvalidOperationException($"Не определен первичный ключ для '{_entityType.Name}'.");

        // Get the PK properties
        var pkProperties = primaryKey.Properties;

        // Get the key values from data
        var keyValues = new object?[pkProperties.Count];
        var allKeyValuesProvided = true;
        var anyKeyValueIsDefault = false;

        for (var i = 0; i < pkProperties.Count; i++)
        {
            var keyName = pkProperties[i].Name;
            if (data.TryGetValue(keyName, out var keyValue))
            {
                keyValues[i] = keyValue;
                if (!IsDefaultValue(pkProperties[i].ClrType, keyValue)) continue;
                anyKeyValueIsDefault = true;
                break;
            }

            allKeyValuesProvided = false;
            break;
        }

        if (allKeyValuesProvided && !anyKeyValueIsDefault)
        {
            // Try to find the entity
            object? entity = null;
            try
            {
                entity = dbContext.Find(_entityType, keyValues);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            if (entity != null)
            {
                // Entity exists, update it
                foreach (var kvp in data)
                {
                    var property = _entityType.GetProperty(kvp.Key);
                    if (property != null && property.CanWrite)
                    {
                        property.SetValue(entity, kvp.Value);
                    }
                }

                dbContext.SaveChanges();
                return this;
            }
        }

        // If we come here, either key values not provided 
        // or key values are default (e.g., zero, null), 
        // or entity not found; insert new

        var newEntity = Activator.CreateInstance(_entityType);
        foreach (var kvp in data)
        {
            var property = _entityType.GetProperty(kvp.Key);
            if (property != null && property.CanWrite)
            {
                property.SetValue(newEntity, kvp.Value);
            }
        }

        dbContext.Add(newEntity!);
        try
        {
            dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            logger.LogError(ex.Message);
            throw;
        }

        return this;
    }
    private static bool IsDefaultValue(Type type, object? value)
    {
        if (type.IsValueType)
        {
            return value == null || value.Equals(Activator.CreateInstance(type));
        }

        return value == null;
    }
    
    public int Count()
    {
        if (_query == null || _entityType == null)
            throw new InvalidOperationException("Запрос не инициализирован. Сначала вызовите From().");

        var countMethod = typeof(Queryable).GetMethods()
            .First(m => m.Name == "Count" && m.GetParameters().Length == 1)
            .MakeGenericMethod(_entityType);
            
        return (int)countMethod.Invoke(null, [_query])!;
    }

    /// <summary>
    /// Выполняет массовое обновление (UPDATE) для записей, соответствующих ранее построенному запросу (WHERE).
    /// </summary>
    /// <param name="setters">Словарь, где ключ - имя поля для обновления, значение - новое значение.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Количество обновленных строк.</returns>
    public async Task<int> ExecuteUpdateAsync(Dictionary<string, object> setters, CancellationToken cancellationToken = default)
    {
        if (_query == null || _entityType == null)
            throw new InvalidOperationException("Запрос не инициализирован. Сначала вызовите From() и Where().");

        var helperMethod = typeof(DynamicQueryBuilder)
            .GetMethod(nameof(ExecuteUpdateAsyncHelper), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(_entityType);

        var task = (Task<int>)helperMethod.Invoke(this, [setters, cancellationToken])!;
        
        return await task;
    }
    
    /// <summary>
    /// Приватный generic-метод, который может работать с IQueryable<T> и вызывать ExecuteUpdateAsync.
    /// </summary>
    private async Task<int> ExecuteUpdateAsyncHelper<TEntity>(Dictionary<string, object> setters, CancellationToken cancellationToken) where TEntity : class
    {
        if (_query == null) return 0;

        var typedQuery = _query.OfType<TEntity>();

        // 1. Находим "шаблон" метода SetProperty, который принимает КОНСТАНТНОЕ значение.s
        //    Ключевое отличие от другой перегрузки: второй параметр НЕ является Expression/Func.
        var setPropertyMethodDefinition = typeof(SetPropertyCalls<TEntity>)
            .GetMethods()
            .Single(m => 
                m.Name == nameof(SetPropertyCalls<TEntity>.SetProperty) &&
                m.GetParameters().Length == 2 &&
                !m.GetParameters()[1].ParameterType.IsGenericType // Второй параметр - это TProperty, а не Func<TEntity, TProperty>
            );

        // 2. Создаем параметр для лямбды (например, `s` в `s => ...`)
        var setPropertyCallsParameter = Expression.Parameter(typeof(SetPropertyCalls<TEntity>), "s");
        Expression body = setPropertyCallsParameter;

        // 3. Динамически строим цепочку вызовов SetProperty
        foreach (var setter in setters)
        {
            var propertyInfo = typeof(TEntity).GetProperty(setter.Key, BindingFlags.Instance | BindingFlags.Public);
            if (propertyInfo == null)
                throw new InvalidOperationException($"Свойство '{setter.Key}' не найдено в типе '{typeof(TEntity).Name}'.");

            // Преобразуем строковое значение в целевой тип свойства.
            var convertedValue = ConvertValueToTargetType(setter.Value, propertyInfo.PropertyType);
            
            // Cоздаем константу с уже правильным типом значения.
            var valueExpression = Expression.Constant(convertedValue, propertyInfo.PropertyType);
            
            // Создаем конкретную версию метода для типа текущего свойства (например, SetProperty<DateTime>(...))
            var concreteSetPropertyMethod = setPropertyMethodDefinition.MakeGenericMethod(propertyInfo.PropertyType);

            // Создаем лямбду для селектора свойства: e => e.PropertyName
            var entityParameter = Expression.Parameter(typeof(TEntity), "e");
            var propertyAccess = Expression.Property(entityParameter, propertyInfo);
            var propertySelector = Expression.Lambda(propertyAccess, entityParameter);
            
            // Создаем константу для значения, приводя его к нужному типу

            // Строим вызов: body = body.SetProperty(e => e.PropertyName, value)
            body = Expression.Call(body, concreteSetPropertyMethod, propertySelector, valueExpression);
        }

        // 4. Создаем финальную лямбду для ExecuteUpdateAsync
        var setPropertyCallsLambda = Expression.Lambda<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>>(
            body, 
            setPropertyCallsParameter
        );

        // 5. Вызываем ExecuteUpdateAsync с построенным деревом выражения
        return await typedQuery.ExecuteUpdateAsync(setPropertyCallsLambda, cancellationToken);
    }
    
    private object? ConvertValueToTargetType(object? value, Type targetType)
    {
        if (value == null)
        {
            // Если тип может быть null (классы или Nullable<T>), возвращаем null.
            if (!targetType.IsValueType || Nullable.GetUnderlyingType(targetType) != null)
                return null;
            // Иначе - ошибка.
            throw new InvalidCastException($"Невозможно присвоить null не-nullable типу '{targetType.Name}'.");
        }

        // Если типы уже совпадают, ничего не делаем.
        if (targetType.IsInstanceOfType(value))
        {
            return value;
        }
        
        // Определяем базовый тип, если он Nullable<T> (например, int? -> int)
        var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        try
        {
            // Используем стандартный System.Convert для большинства преобразований (string -> int, double, etc.)
            // Специальная обработка для Guid, так как Convert.ChangeType его не поддерживает по умолчанию.
            if (underlyingType == typeof(Guid) && value is string guidString)
            {
                return Guid.Parse(guidString);
            }

            return Convert.ChangeType(value, underlyingType);
        }
        catch (Exception ex)
        {
            // Оборачиваем ошибку в более информативное исключение.
            throw new InvalidCastException($"Не удалось преобразовать значение '{value}' (тип: {value.GetType().Name}) в целевой тип {targetType.Name}.", ex);
        }
    }
}
