using Application.Base.Factories.Contracts;
using Domain.Enums.DefAttributes;
using Domain.Enums.DefAttributesItems;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Repositories.Replicator;
using Replicator.Contracts.Services.Execution.EntityTypes;
using Replicator.Contracts.Services.Execution.Query;
using Replicator.Dtos.Attributes;
using Replicator.Dtos.Export;
using Replicator.Dtos.Topology;
using Replicator.Rules.Abstractions.Services;
using MediatR;
using Replicator.Handlers.UserFunctions.Queries.GetDestDepts;
using Replicator.Services.Query.Options;

namespace Replicator.Factories;

public class ExportTasksFactory(
    IDynamicDbContextFactory dbContextFactory,
    IQueryExecutor queryExecutor,
    IEntityTypeService entityTypeService,
    ILastExportRunDateRepository lastExportRunDateRepo,
    IMediator mediator,
    ILogger<ExportTasksFactory> logger) : IExportTasksFactory
{
    public async Task<List<ExportTaskInfo>> CreateAsync(
        ExportContext context,
        SiteNodeDto sourceNode, 
        SiteNodeDto destinationNode,
        IReadOnlyList<PackageMetadataAttributesDto> allExportableRules, // <--- ПРИНИМАЕМ ОБЩИЙ СПИСОК
        IAttributeInterpreter attributeInterpreter,
        CancellationToken cancellationToken)
    {
        var tasks = new List<ExportTaskInfo>();
        await using var dbContext = dbContextFactory.CreateDbContext() ?? throw new InvalidOperationException("Не удалось создать динамический DbContext.");

        // Итерируемся не по подпискам, а по всем возможным правилам
        foreach (var ruleMeta in allExportableRules)
        {
            try
            {
                long[]? departmentIds = null; 
                var appObjDefId = ruleMeta.AppObjDefId;
                
                var lastRunDateEntity = await lastExportRunDateRepo.GetByIdAsync(appObjDefId, destinationNode.AppSiteId, cancellationToken);
                var lastRunDate = lastRunDateEntity?.RunDate ?? DateTime.MinValue;
                
                var tableSource = await attributeInterpreter.GetTableSourceAsync(ruleMeta.ObjectId);
                var isInstFilterRequired = await attributeInterpreter.IsInstFilterRequiredAsync(ruleMeta.ObjectId);
                if (isInstFilterRequired)
                {
                    logger.LogInformation("[Задача: {TableSource}]: Требуется фильтрация по департаментам,  для сайта с кодом {DestCode}.", tableSource, destinationNode.AppSiteCode);
                    
                    var destDeptsViewModel = await mediator.Send(new GetDestDeptsQuery
                    {
                        // UstanovkiKod и AppSiteCode должны быть взаимозаменяемы.
                        // Передаем код сайта-получателя.
                        TargetSiteList = [destinationNode.AppSiteCode],
                        TableName = tableSource
                    }, cancellationToken);
                    
                    departmentIds = destDeptsViewModel.Departments?.Select(d => d.DeptId).ToArray();
                    
                    if (departmentIds == null || !departmentIds.Any())
                    {
                        logger.LogWarning("[Задача: {TableSource}]: Фильтр по департаментам включен, но для сайта {DestCode} не найдено ни одного департамента. Задача пропущена.", tableSource, destinationNode.AppSiteCode);
                    }
                }
                
                entityTypeService.Init(dbContext, tableSource);
                
                var filterApplyMethod = await attributeInterpreter.GetJoinApplyMethodsAsync(ruleMeta.ObjectId);
                var genericFilter = await attributeInterpreter.GetGenericFilter(ruleMeta.ObjectId);
                
                var dateFieldExists = !string.IsNullOrEmpty(entityTypeService.DateField);
                var useTimeFilter = dateFieldExists && await attributeInterpreter.IsTimeFilterRequiredAsync(ruleMeta.ObjectId);
                
                var countOptions = new QueryOptions
                {
                    TableSource = tableSource,
                    DateFieldName = useTimeFilter ? entityTypeService.DateField : null,
                    RunDate = lastRunDate,
                    DepartmentIds = departmentIds,
                    GenericFilter = genericFilter,
                    FilterApplyMethod = filterApplyMethod,
                    Context = context
                };
                
                var count = queryExecutor.GetCount(countOptions);

                // Если для данной пары (правило, сайт-получатель) есть данные (count > 0),
                // значит, подписка активна и данные нужно отправлять. Мы создаем задачу.
                // Если данных нет, мы просто ничего не делаем, задача не создается.
                if (count > 0)
                {
                    logger.LogInformation("Обнаружены данные ({Count} строк) для правила '{RuleGuid}' и сайта '{DestCode}'. Создается задача.", 
                        count, ruleMeta.AppObjectGuid, destinationNode.AppSiteCode);
                    
                    var fieldsConfiguration = await attributeInterpreter.GetDefItemsAttributesAsync(ruleMeta.ObjectId);
                    var selectMethod = await attributeInterpreter.GetSelectFieldsMethodAsync(ruleMeta.ObjectId);
                    
                    // Создаем новый DTO метаданных специально для этой задачи,
                    // подставляя правильный DestinationSite.
                    var taskMetadata = ruleMeta with
                    {
                        AppSiteID = destinationNode.AppSiteId,
                        AppSiteCode = destinationNode.AppSiteCode,
                        DestinationSite = destinationNode.AppSiteId, // <--- Подставляем ID получателя
                        RunDate = lastRunDate,
                        ExportStartDate = DateTime.UtcNow
                    };
                    
                    tasks.Add(new ExportTaskInfo(
                        Metadata: taskMetadata, 
                        FieldsConfiguration: fieldsConfiguration, 
                        TableSource: tableSource,
                        QueryFilter: genericFilter,
                        QueryFilterMethod: filterApplyMethod,
                        IsEncodeDeptRequired: await attributeInterpreter.IsEncodeDeptRequiredAsync(ruleMeta.ObjectId),
                        IsInstFilterRequired: await attributeInterpreter.IsInstFilterRequiredAsync(ruleMeta.ObjectId),
                        IsTimeFilterRequired: useTimeFilter, 
                        MethodForSelect: selectMethod, 
                        FieldsToSelect: GetFieldsToSelect(fieldsConfiguration.Attributes ?? [], entityTypeService, selectMethod),
                        Context: context));
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при подготовке задачи для правила {ObjectId} и сайта {DestCode}", ruleMeta.ObjectId, destinationNode.AppSiteCode);
            }
        }
        return tasks;
    }
    

    
    /// <summary>
    /// Определяет список полей для выборки из БД на основе конфигурации и метода выбора.
    /// </summary>
    private static IEnumerable<string> GetFieldsToSelect(
        List<Domain.Models.Attributes.AppObjectDefItemAttributesItem> fieldAttributes, 
        IEntityTypeService entityTypeService, 
        SelFieldMethods selectMethod)
    {
        var allDbColumns = entityTypeService.EntityTypeMetadata!.GetProperties().Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var primaryKeyFields = entityTypeService.PrimaryKeyFields.ToHashSet(StringComparer.OrdinalIgnoreCase);
        
        IEnumerable<string> resultFields;
        
        if (selectMethod == SelFieldMethods.AllExceptExcluded)
        {
            var excludedColumns = fieldAttributes
                .Where(attr => attr.FieldAction == FieldActions.Exclude && !string.IsNullOrEmpty(attr.Column))
                .Select(attr => attr.Column)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            
            // Убираем PK из списка исключаемых
            // Даже если PK случайно пометили как Exclude, он все равно будет выгружен.
            excludedColumns.ExceptWith(primaryKeyFields);

            resultFields = allDbColumns.Except(excludedColumns);
        }
        else // SelFieldMethods.OnlySelected
        {
            var selectedFields = fieldAttributes
                .Where(attr => attr.FieldAction == FieldActions.Include && !string.IsNullOrEmpty(attr.Column))
                .Select(attr => attr.Column)
                .Where(col => allDbColumns.Contains(col))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            
            // Добавляем PK к списку выбранных <---
            selectedFields.UnionWith(primaryKeyFields);
            
            resultFields = selectedFields;
        }

        return resultFields;
    }
}