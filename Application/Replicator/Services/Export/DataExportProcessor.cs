using Application.Base.Factories.Contracts;
using Domain.Enums.DefAttributesItems;
using Extensions.Json;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using Querying;
using Replicator.Contracts.Services.Execution.Encoder;
using Replicator.Contracts.Services.Execution.EntityTypes;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Contracts.Services.Execution.Query;
using Replicator.Dtos.Export;
using Replicator.Models;
using MediatR;
using Replicator.Handlers.UserFunctions.Queries.GetDestDepts;
using Replicator.Services.Query.Options;

namespace Replicator.Services.Export;

public class DataExportProcessor(
    IDynamicDbContextFactory dbContextFactory,
    IQueryExecutor queryExecutor,
    IEntityTypeService entityTypeService,
    IMediator mediator,
    IDepartmentIdEncoder departmentIdEncoder,
    IJsonDataExporter jsonDataExporter,
    IJsonSchemaExporter jsonSchemaExporter,
    IFileNameGenerator fileNameGenerator, 
    ILogger<DataExportProcessor> logger): IDataExportProcessor
{
    public async Task<ExportResultTable?> ProcessTableAsync(ExportTaskInfo taskInfo, string tempFolder, CancellationToken cancellationToken)
    {
        var ruleStartDate = DateTime.Now.ToUniversalTime();
        logger.LogInformation("[Задача: {TaskInfoTableSource}]: Начало обработки.", taskInfo.TableSource);
        
        long[]? departmentIds = null;
        
        // === ПОЛУЧЕНИЕ СПИСКА ДЕПАРТАМЕНТОВ, ЕСЛИ НУЖНО ===
        if(taskInfo.IsInstFilterRequired)
        {
            logger.LogInformation("[Задача: {TableSource}]: Требуется фильтрация по департаментам получателя.", taskInfo.TableSource);
            
            var destDeptsViewModel = await mediator.Send(new GetDestDeptsQuery
            {
                // Предполагаем, что AppSiteCode - это то, что ожидает функция
                TargetSiteList = [taskInfo.Metadata.AppSiteCode!],
                TableName = taskInfo.TableSource
            }, cancellationToken);
            
            departmentIds = destDeptsViewModel.Departments?.Select(d => d.DeptId).ToArray();

            if (departmentIds == null || !departmentIds.Any())
            {
                logger.LogWarning("[Задача: {TableSource}]: Фильтр по департаментам включен, но не найдено ни одного департамента для сайта-получателя. Данные не будут экспортированы.", taskInfo.TableSource);
            }
            logger.LogInformation("[Задача: {TableSource}]: Получено {Count} департаментов для фильтрации.", taskInfo.TableSource, departmentIds.Length);
        }
        
        await using var dbContext = dbContextFactory.CreateDbContext();
        var qb = queryExecutor.CreateQueryBuilder(dbContext!);
        entityTypeService.Init(dbContext!, taskInfo.TableSource);
        
        var lastRunDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
        var (dataFile, schemaFile) = fileNameGenerator.GenerateFileNames(taskInfo.Metadata, taskInfo.TableSource, tempFolder, lastRunDate);
        
        // 1. ОПРЕДЕЛЯЕМ КОНФИГУРАЦИЮ ПОЛЕЙ
        var fieldAttributes = taskInfo.FieldsConfiguration.Attributes ?? [];
        
        // 2. Получаем готовый список полей для SELECT из taskInfo.
        var columnsToSelect = taskInfo.FieldsToSelect.ToList();
        
        // 3. ОПРЕДЕЛЯЕМ, КАКИЕ ПОЛЯ ЗАПРАШИВАТЬ ИЗ БД
        var stampedColumns = fieldAttributes
            .Where(attr => attr.FieldAction == FieldActions.Stamp && !string.IsNullOrEmpty(attr.Column))
            .Select(attr => attr.Column);
        
        var finalOutputKeys = columnsToSelect.Concat(stampedColumns).Distinct().ToList();
        
        // 4. Получаем первую страницу данных, передавая список полей для SELECT
        var firstPage = await FetchPageAsync(taskInfo, columnsToSelect, 0, 2000, departmentIds);
        if (firstPage.Count == 0)
        {
            logger.LogInformation("[Задача: {TableSource}]: Нет данных для экспорта.", taskInfo.TableSource);
            return null;
        }
        
        // 5. Генерируем карту псевдонимов на основе ключей из первой страницы данных
        var aliasMap = finalOutputKeys.GenerateAliases();
        
        // 6. Начинаем запись
        await using var pagedDataWriter = await jsonDataExporter.CreatePagedWriterAsync(dataFile, taskInfo.Metadata);
        
        // 7. Обрабатываем и записываем первую страницу
        var processedFirstPage = await ProcessPageAsync(firstPage, taskInfo, entityTypeService.EntityTypeMetadata!, aliasMap, finalOutputKeys, cancellationToken);
        await pagedDataWriter.WritePageAsync(processedFirstPage);
        
        // 8. Обрабатываем оставшиеся страницы
        var currentPage = 1;
        bool hasMoreData;
        do
        {
            var page = await FetchPageAsync(taskInfo, columnsToSelect, currentPage * 2000, 2000, departmentIds);
            hasMoreData = page.Any();

            if (!hasMoreData) continue;
            var processedPage = await ProcessPageAsync(page, taskInfo, entityTypeService.EntityTypeMetadata!, aliasMap, finalOutputKeys, cancellationToken);
            await pagedDataWriter.WritePageAsync(processedPage);
            currentPage++;
        } while (hasMoreData && !cancellationToken.IsCancellationRequested);
        
        // 9. Завершение и сохранение схемы с псевдонимами
        logger.LogInformation("[Задача: {TableSource}]: Экспорт завершен. Строк: {TotalRowsWritten}.", taskInfo.TableSource, pagedDataWriter.TotalRowsWritten);
        await jsonSchemaExporter.SaveSchemaAsync(
            entityTypeService.EntityTypeMetadata!, 
            taskInfo.Metadata.PackageId,
            schemaFile, 
            aliasMap,
            finalOutputKeys
        );
        
        // 9.1. Собираем поля, которые нужно обновить в БД, из атрибутов "Stamp"
        var valuesToUpdate = fieldAttributes
            .Where(attr => attr.FieldAction == FieldActions.Stamp)
            .ToDictionary(attr => attr.Column, object (attr) => attr.GenericValue);
        
        
        // 9.2. Если есть что обновлять и используется временной фильтр, выполняем обновление
        if (valuesToUpdate.Any() && taskInfo.IsTimeFilterRequired)
        {
            // Используем новый экземпляр QueryBuilder, чтобы не влиять на предыдущие запросы
            var updateQb = queryExecutor.CreateQueryBuilder(dbContext!);
            await queryExecutor.UpdateStampValuesAsync(
                updateQb, 
                taskInfo.TableSource, 
                entityTypeService.DateField!, 
                taskInfo.Metadata.RunDate,    
                valuesToUpdate
            );
        }
        
        //10. Данные для compose.json
        var composeItem = new AmsrComposeItemModel
        {
            DataFileId = taskInfo.Metadata.PackageId,
            DataFileName = Path.GetFileName(dataFile),
            AppObjectId = taskInfo.Metadata.ObjectId,
            AppObjectDefId = taskInfo.Metadata.AppObjDefId,
            RunDate = ruleStartDate, 
            Created = DateTime.Now.ToUniversalTime(),
            RowsCount = pagedDataWriter.TotalRowsWritten
        };
        var updatedMetadata = taskInfo.Metadata with { RunDate = lastRunDate };
        
        return new ExportResultTable(composeItem, updatedMetadata);
    }
    
    private Task<List<Dictionary<string, object?>>> FetchPageAsync(ExportTaskInfo ti, List<string> columnsToSelect, int skip, int take, long[]? departmentIds)
    {
        var executeOptions = new QueryOptions
        {
            TableSource = ti.TableSource,
            Columns = columnsToSelect,
            DateFieldName = ti.IsTimeFilterRequired ? entityTypeService.DateField : null,
            RunDate = ti.Metadata.RunDate,
            DepartmentIds = departmentIds,
            GenericFilter = ti.QueryFilter,
            FilterApplyMethod = ti.QueryFilterMethod,
            Context = ti.Context,
            Skip = skip,
            Take = take
        };
        
        logger.LogDebug("[Задача: {TableSource}]: Запрос данных (skip: {skip}, take: {take}).", ti.TableSource, skip, take);

        if (!columnsToSelect.Any())
        {
            logger.LogWarning("[Задача: {TableSource}]: После применения правил не осталось полей для выбора. Будет возвращен пустой результат.", ti.TableSource);
            return Task.FromResult(new List<Dictionary<string, object?>>());
        }

        return Task.FromResult(queryExecutor.Execute(executeOptions));
    }
    
    private async Task<List<Dictionary<string, object?>>> ProcessPageAsync(List<Dictionary<string, object?>> page, ExportTaskInfo ti, 
        IEntityType entityType, Dictionary<string, string> aliasMap, List<string> finalOutputKeys, CancellationToken ct)
    {
        // 1. Применяем кодирование департамента, если оно требуется.
        //    Работает с исходными данными из БД.
        var processedPage = ti.IsEncodeDeptRequired
            ? await departmentIdEncoder.EncodeDepartmentIdAsync(page, ti.TableSource, entityType, ct)
            : page;
        
        // 2. Находим атрибуты для "Stamp" значений. Делаем это один раз для всей страницы.
        var stampAttributes = ti.FieldsConfiguration.Attributes?
            .Where(attr => attr.FieldAction == FieldActions.Stamp && !string.IsNullOrEmpty(attr.Column))
            .ToList();

        // 3. Обрабатываем каждую строку, чтобы создать ее финальный вид перед записью в JSON.
        var finalPage = processedPage.Select(originalRow =>
        {
            // Создаем новый словарь, начиная с данных, полученных из БД.
            var finalRow = finalOutputKeys
                .Where(originalRow.ContainsKey) // Берем только те ключи, что есть в исходной строке
                .ToDictionary(key => key, key => originalRow[key]);
            
            // Если есть правила "штамповки", применяем их.
            // Это добавит НОВЫЕ поля или ПЕРЕЗАПИШЕТ существующие.
            if (stampAttributes != null && stampAttributes.Count != 0)
            {
                foreach (var stampAttr in stampAttributes)
                {
                    // Ключом является имя, указанное в атрибуте (`Column`),
                    // а значением - `GenericValue`.
                    finalRow[stampAttr.Column] = stampAttr.GenericValue;
                }
            }
            
            // Преобразуем ВСЕ ключи (и из БД, и "штампованные") в псевдонимы.
            return finalRow.ToDictionary(
                kvp => aliasMap.GetValueOrDefault(kvp.Key, kvp.Key), // Заменяем ключ на псевдоним
                kvp => kvp.Value
            );

        }).ToList();

        return finalPage;
    }
}