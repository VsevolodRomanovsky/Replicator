using Domain.Enums.DefAttributes;
using Domain.Enums.DefAttributesItems;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Contracts.Services.Execution.Settings;
using Replicator.Dtos.Export;
using Replicator.Contracts.Services.Execution.EntityTypes;

namespace Replicator.Services.Export;

public class PreparationExportService(
    IPreparationExportIteratorService iterator,
    IDirectoryManager directoryManager,
    ILogger<PreparationExportService> logger) : IPreparationExportService
{
    public async Task<List<ExportConfiguration>> PrepareExportAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Этап 1: Запуск итератора для подготовки конфигураций экспорта...");
        
        directoryManager.CreateExportFolders();
        
        var configurations = await iterator.CreateAllConfigurationsAsync(cancellationToken);
        
        return configurations;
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

        // SelFieldMethods.OnlySelected
        // Выбираем только те поля, которые явно помечены как Include.
    }
}