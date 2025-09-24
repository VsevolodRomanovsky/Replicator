using System.Runtime.CompilerServices;
using Domain.Enums;
using Domain.Models.Settings;
using Extensions;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Providers;
using Replicator.Rules.Abstractions.Providers;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Contracts.Services.Execution.Import;
using Replicator.Dtos.Import;
using Replicator.Rules.Services;
using Replicator.ViewModels;

namespace Replicator.Services.Import;

public class PreparationImportService(
    ISettingContextProvider settingContextProvider,
    IPackageFinderService packageFinderService,
    IJsonComposeExporter composeExporter,
    IAttributeContextProvider attributeContextProvider,
    ILogger<PreparationImportService> logger
    ): IPreparationImportService
{
    public async IAsyncEnumerable<ImportConfiguration> PrepareAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var settings = settingContextProvider.GetSettingContext().Settings;
        var sortedPackages = packageFinderService.FindAndSortPackages(settings.Folder.ImpPending);
        if (!sortedPackages.Any())
        {
            logger.LogInformation("Не найдено пакетов для импорта.");
            yield break;
        }

        foreach (var packageInfo in sortedPackages)
        {
            if (cancellationToken.IsCancellationRequested) yield break;
            
            ImportConfiguration? configuration = null;
            try
            {
                // Пытаемся подготовить конфигурацию для пакета.
                configuration = await TryCreateConfigurationForPackageAsync(packageInfo, settings.Folder);
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Критическая ошибка при подготовке пакета {PackageName}. Пакет будет пропущен.", packageInfo.PackageName);
                // Если ошибка (например, архив битый), `configuration` остается null, и мы переходим к следующему.
            }
            
            // `yield return` теперь находится вне `try-catch` и возвращает конфигурацию, если она была успешно создана.
            if (configuration != null)
            {
                yield return configuration;
            }
        }
        
        logger.LogInformation("Подготовка всех доступных пакетов завершена.");
    }

    /// <summary>
    /// Вспомогательный асинхронный итератор, который содержит логику,
    /// которая может выбросить исключение и содержит `yield return`.
    /// </summary>
    private async Task<ImportConfiguration?> TryCreateConfigurationForPackageAsync(
        PackageToProcessInfo packageInfo, FolderSettings settings)
    {
        var packageTempPath = Path.Combine(settings.ImpTemp, Path.GetFileNameWithoutExtension(packageInfo.PackageName));
        
        packageInfo.FilePath.UnzipToTempDir(packageTempPath);
        
        var composeFilePath = Path.Combine(packageTempPath, "compose.json");
        var composeModel = await composeExporter.ReadComposeAsync(composeFilePath);

        if (composeModel?.AmsrComposeItems == null)
        {
            logger.LogError("Файл compose.json не найден или поврежден в пакете {PackageName}.", packageInfo.PackageName);
            // Если compose битый, чистим за собой и возвращаем null
            Directory.Delete(packageTempPath, true);
            return null;
        }
        
        var importTasks = await CreateTasksFromComposeModelAsync(composeModel, attributeContextProvider, packageTempPath);
        
        // Возвращаем конфигурацию, включающую путь к ОРИГИНАЛЬНОМУ архиву.
        return new ImportConfiguration(packageInfo.FilePath, packageTempPath, importTasks);
    }

    /// <summary>
    /// Инкапсулирует логику создания списка задач из compose-файла.
    /// </summary>
    private async Task<List<ImportTaskInfo>> CreateTasksFromComposeModelAsync(AmsrComposeViewModel composeModel,
        IAttributeContextProvider attributeProvider, string packageTempPath)
    {
        var importTasks = new List<ImportTaskInfo>();
        var attributeInterpreter = new AttributeInterpreter(attributeProvider, DefTypes.Import);

        foreach (var item in composeModel.AmsrComposeItems)
        {
            if (!Guid.TryParse(item.AppObjectId.ToString(), out var appObjectId)) { continue; }
            var rule = await attributeInterpreter.GetRuleDefinitionAsync(appObjectId);
            if (rule == null) { /* ...лог... */ continue; }
             
            var dataFileName = item.DataFileName;
            var schemaFileName = dataFileName.Replace("-data.json", "-schema.json");
            var dataFilePath = Path.Combine(packageTempPath, dataFileName);
            var schemaFilePath = Path.Combine(packageTempPath, schemaFileName);
            if (!File.Exists(dataFilePath) || !File.Exists(schemaFilePath)) { /* ...лог... */ continue; }
             
            importTasks.Add(new ImportTaskInfo
            {
                Order = rule.Order,
                AppObjectId = appObjectId,
                AppObjectDefId = item.AppObjectDefId,
                TableTarget = await attributeInterpreter.GetTableTargetAsync(appObjectId),
                UpdateMethod = rule.UpdateMethod,
                IsEncodeDeptRequired = await attributeInterpreter.IsEncodeDeptRequiredAsync(appObjectId),
                InstFilter = await attributeInterpreter.IsInstFilterRequiredAsync(appObjectId),
                DataFilePath = dataFilePath,
                SchemaFilePath = schemaFilePath
            });
        }
        return importTasks.OrderBy(t => t.Order).ToList();
    }
}