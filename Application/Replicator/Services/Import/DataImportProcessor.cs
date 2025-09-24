using System.Globalization;
using Application.Base.Factories.Contracts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Helpers;
using Replicator.Contracts.Services.Execution.Import;
using Replicator.Dtos.Import;
using Replicator.Handlers.UserFunctions.Queries.DecodeDeptId;

namespace Replicator.Services.Import;

public class DataImportProcessor(
    ILogger<DataImportProcessor> logger,
    IJsonImporter jsonImporter,
    IImportValidatorFactory importValidatorFactory,
    IMediator mediator, 
    IDynamicDbContextFactory dbContextFactory): IDataImportProcessor
{
    private const int DatabaseBatchSize = 10000;

    public async Task ProcessImportTaskAsync(ImportTaskInfo taskInfo, CancellationToken cancellationToken)
    {
        logger.LogInformation("[Задача: {TableTarget}] Начало обработки файла {DataFile}", 
            taskInfo.TableTarget, Path.GetFileName(taskInfo.DataFilePath));
        
        // 1. Создаем DbContext для этой конкретной задачи.
        // Это гарантирует изоляцию при параллельном выполнении.
        await using var dbContext = dbContextFactory.CreateDbContext();
        if (dbContext == null)
        {
            throw new InvalidOperationException($"Не удалось создать DbContext для задачи '{taskInfo.TableTarget}'.");
        } 
        
        // Буфер для накопления строк
        var batch = new List<Dictionary<string, object?>>();
        var totalRowsProcessed = 0;
        
        // 2. Используем потоковое чтение JSON, чтобы не загружать весь файл в память.
        // Метод StreamAndRemapData должен быть реализован в IJsonImporter.
        var dataStream = jsonImporter.StreamAndRemapData(taskInfo.DataFilePath, taskInfo.SchemaFilePath);
        
        await foreach (var row in dataStream.WithCancellation(cancellationToken))
        {
            batch.Add(row);
            totalRowsProcessed++;

            // 3. Когда буфер (пакет) заполнен, обрабатываем и записываем его в БД.
            if (batch.Count >= DatabaseBatchSize)
            {
                await ProcessAndSaveChangesBatchAsync(batch, taskInfo, dbContext, cancellationToken);
                batch.Clear(); // Очищаем буфер для следующего пакета
            }
        }
        
        // 4. Обрабатываем последний, неполный пакет, если он остался.
        if (batch.Any())
        {
            await ProcessAndSaveChangesBatchAsync(batch, taskInfo, dbContext, cancellationToken);
        }
        
        logger.LogInformation("[Задача: {TableTarget}] Обработка файла завершена. Всего обработано строк: {TotalRows}", taskInfo.TableTarget, totalRowsProcessed);
    }
    
    /// <summary>
    /// Выполняет всю логику обработки (декодирование, валидация) и сохранения одного пакета данных.
    /// </summary>
    private async Task ProcessAndSaveChangesBatchAsync(List<Dictionary<string, object?>> batch, ImportTaskInfo taskInfo,
        DbContext dbContext, CancellationToken ct)
    {
        logger.LogDebug("[Задача: {TableTarget}] Обработка пакета из {Count} строк.", taskInfo.TableTarget, batch.Count);
        
        // Шаг 2.1: Декодирование Department ID (если требуется)
        var dataToProcess = taskInfo.IsEncodeDeptRequired 
            ? await DecodeDepartmentIds(batch, taskInfo.TableTarget, ct) 
            : batch;
        
        // Шаг 2.2: Валидация данных по схеме
        var validator = importValidatorFactory.Create(taskInfo.SchemaFilePath);
        var validatedData = validator.ValidateAndPrepareData(dataToProcess);
        
        if (!validatedData.Any())
        {
            logger.LogWarning("[Задача: {TableTarget}] После валидации в пакете не осталось данных для записи.", taskInfo.TableTarget);
            return;
        }
        
        // Шаг 2.3: Применение изменений к DbContext (без SaveChanges)
        logger.LogDebug("[Задача: {TableTarget}] Применение изменений к DbContext...", taskInfo.TableTarget);
        await ApplyChangesToContext(validatedData, taskInfo, dbContext, ct);
        
        // Шаг 2.4: Сохранение всех накопленных изменений в одной транзакции
        try
        {
            logger.LogInformation("[Задача: {TableTarget}] Сохранение пакета из {Count} строк в БД...", taskInfo.TableTarget, validatedData.Count);
            await dbContext.SaveChangesAsync(ct);
            logger.LogInformation("[Задача: {TableTarget}] Пакет успешно сохранен.", taskInfo.TableTarget);
        }
        catch(DbUpdateException ex)
        {
            logger.LogCritical(ex, "[Задача: {TableTarget}] Ошибка при сохранении пакета в БД.", taskInfo.TableTarget);
            // Здесь можно добавить логику для разбора Entries из исключения, чтобы понять, какая запись вызвала ошибку.
        }
    }

    /// <summary>
    /// Находит или создает сущности в DbContext, но НЕ вызывает SaveChanges.
    /// </summary>
    private async Task ApplyChangesToContext(List<Dictionary<string, object?>> validatedData, ImportTaskInfo taskInfo,
        DbContext dbContext, CancellationToken ct)
    {
        var entityType = FindEntityTypeByName(dbContext, taskInfo.TableTarget);
        if (entityType == null)
        {
            throw new InvalidOperationException($"Тип сущности для таблицы/DbSet '{taskInfo.TableTarget}' не найден в динамическом DbContext.");
        }
        
        var pkProperties = dbContext.Model.FindEntityType(entityType)!.FindPrimaryKey()!.Properties;
        var pkPropertyNames = pkProperties.Select(p => p.Name).ToList();

        foreach (var row in validatedData)
        {
            // 1. Получаем НЕ ТОЛЬКО значения ключей, но и их ОЖИДАЕМЫЕ ТИПЫ из модели EF Core.
            var keyValues = new object?[pkProperties.Count];
            
            for(var i = 0; i < pkProperties.Count; i++)
            {
                var pkProperty = pkProperties[i]; // Получаем метаданные свойства PK
                var pkName = pkProperty.Name;
                var pkExpectedType = pkProperty.ClrType; // <-- Получаем тип, который ожидает EF (например, typeof(decimal))

                if (row.TryGetValue(pkName, out var originalValue))
                {
                    // 2. Вызываем хелпер для приведения типа значения ключа к ожидаемому.
                    keyValues[i] = ConvertValueToTargetType(originalValue, pkExpectedType);
                }
                else
                {
                    // Если ключ отсутствует в данных, это ошибка
                    throw new InvalidOperationException($"Значение для первичного ключа '{pkName}' отсутствует во входящих данных.");
                }
            }
            
            // TODO: Реализовать логику выбора Insert/Update на основе taskInfo.UpdateMethod
            
            var existingEntity = await dbContext.FindAsync(entityType, keyValues, ct);
            
            if (existingEntity != null)
            {
                // ОБНОВЛЕНИЕ
                foreach (var property in entityType.GetProperties().Where(p => p.CanWrite && !pkPropertyNames.Contains(p.Name)))
                {
                    if (row.TryGetValue(property.Name, out var newValue))
                    {
                       
                        var convertedValue = newValue != null ? Convert.ChangeType(newValue, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType) : null;
                        property.SetValue(existingEntity, convertedValue);
                    }
                }
            }
            else
            {
                // ВСТАВКА
                var newEntity = Activator.CreateInstance(entityType)!;
                foreach (var property in entityType.GetProperties().Where(p => p.CanWrite))
                {
                    if (row.TryGetValue(property.Name, out var newValue))
                    {
                        var convertedValue = newValue != null ? Convert.ChangeType(newValue, Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType) : null;
                        property.SetValue(newEntity, convertedValue);
                    }
                }
                await dbContext.AddAsync(newEntity, ct);
            }
        }
    }
    
    /// <summary>
    /// Вспомогательный метод для безопасного преобразования типа значения, полученного из JSON,
    /// в тип, который ожидается свойством сущности EF Core.
    /// </summary>
    private object? ConvertValueToTargetType(object? value, Type targetType)
    {
        if (value == null) return null;
        
        // Определяем базовый тип, если он Nullable<T> (например, int? -> int)
        var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        // Если типы уже совпадают, ничего не делаем.
        if (value.GetType() == underlyingType) return value;
        
        try
        {
            // Используем System.Convert.ChangeType, он справится с большинством преобразований (long -> decimal, int -> string и т.д.)
            return Convert.ChangeType(value, underlyingType, CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при преобразовании значения '{Value}' (тип: {SourceType}) в целевой тип {TargetType}.", 
                value, value.GetType().Name, underlyingType.Name);
            // Возвращаем null или бросаем исключение в зависимости от бизнес-требований.
            // Для импорта данных лучше пробросить, чтобы не потерять данные тихо.
            throw new InvalidCastException($"Не удалось преобразовать значение '{value}' в тип {underlyingType.Name}.", ex);
        }
    }

    private async Task<List<Dictionary<string, object?>>> DecodeDepartmentIds(List<Dictionary<string, object?>> data, string tableName, CancellationToken ct)
    {
        const string deptIdField = "DepartamentId";
        const string altDeptIdField = "DeptId";

        var uniqueDeptIds = data
            .Select(row => (row.TryGetValue(deptIdField, out var value) ? value : row.GetValueOrDefault(altDeptIdField))?.ToString())
            .Where(id => !string.IsNullOrEmpty(id))
            .Distinct()
            .ToList();

        if (uniqueDeptIds.Count == 0)
        {
            logger.LogDebug("Поля для декодирования департаментов не найдены. Пропускаем шаг.");
            return data;
        }

        logger.LogInformation("Обнаружено {Count} уникальных ID департаментов для декодирования.", uniqueDeptIds.Count);

        var decodedResult = await mediator.Send(new GeyDecodedDeptIdsQuery { EncodedDeptIds = uniqueDeptIds!, TableName = tableName }, ct);
        
        var decodingMap = decodedResult.DecodedDeptIds?.ToDictionary(d => d.EncodedDepartmentId, d => (object)d.DepartmentId);

        if (decodingMap == null) return data;

        // Заменяем значения в исходных данных
        foreach (var row in data)
        {
            if (row.TryGetValue(deptIdField, out var departamentId) && departamentId != null)
            {
                if (decodingMap.TryGetValue(departamentId.ToString()!, out var decodedValue))
                    row[deptIdField] = decodedValue;
            }
            else if (row.TryGetValue(altDeptIdField, out var deptId) && deptId != null)
            {
                if (decodingMap.TryGetValue(deptId.ToString()!, out var decodedValue))
                    row[altDeptIdField] = decodedValue;
            }
        }
        
        return data;
    }
    
    private Type? FindEntityTypeByName(DbContext dbContext, string dbSetName)
    {
        var dbSetProperty = dbContext.GetType().GetProperty(dbSetName);

        if (dbSetProperty == null)
        {
            return null;
        }

        // Получаем IQueryable, чтобы из него извлечь ElementType
        var queryable = (IQueryable?)dbSetProperty.GetValue(dbContext);
        
        return queryable?.ElementType;
    }
}