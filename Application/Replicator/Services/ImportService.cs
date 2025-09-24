using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution;
using Replicator.Contracts.Services.Execution.Import;
using Replicator.Dtos.Import;

namespace Replicator.Services;

public class ImportService(
    IPreparationImportService preparationService,
    ICompletionImportService completionService, 
    IServiceScopeFactory scopeFactory,
    ILogger<ImportService> logger)
    : IImportService
{
        
    private const int MaxParallelTasks = 4;

    public async Task Import(CancellationToken cancellationToken)
    {
        logger.LogInformation("Запуск процесса импорта...");
        
        await foreach (var config in preparationService.PrepareAsync(cancellationToken))
        {
            var packageName = Path.GetFileName(config.OriginalArchivePath);
            logger.LogInformation("====== НАЧАЛО ОБРАБОТКИ ПАКЕТА: {PackageName} ======", packageName);
            
            bool processingSucceeded = true; // Флаг для отслеживания успеха
            try
            {
                if (!config.Tasks.Any())
                {
                    logger.LogWarning("Пакет {PackageName} не содержит задач для импорта. Пропускаем выполнение.", packageName);
                }
                else
                {
                    await ExecuteTasksInGroupsAsync(config, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                processingSucceeded = false;
                logger.LogCritical(ex, "Критическая ошибка при ВЫПОЛНЕНИИ задач из пакета {PackageName}. Пакет НЕ будет финализирован.", packageName);
            }
            finally
            {
                // === КЛЮЧЕВАЯ ЛОГИКА ===
                // Мы вызываем финализацию ТОЛЬКО если обработка прошла успешно (не было исключений).
                if (processingSucceeded)
                {
                    await completionService.FinalizePackageProcessingAsync(config.OriginalArchivePath, config.TempFolder);
                    logger.LogInformation("====== УСПЕШНОЕ ЗАВЕРШЕНИЕ ПАКЕТА: {PackageName} ======", packageName);
                }
            }
        }
        
        logger.LogInformation("Процесс импорта полностью завершен.");
    }
    
    /// <summary>
    /// Инкапсулирует логику параллельного выполнения задач для одной конфигурации.
    /// </summary>
    private async Task ExecuteTasksInGroupsAsync(ImportConfiguration config, CancellationToken cancellationToken)
    {
        var taskGroups = config.Tasks
            .GroupBy(t => t.Order)
            .OrderBy(g => g.Key);

        foreach (var group in taskGroups)
        {
            if (cancellationToken.IsCancellationRequested) break;

            logger.LogInformation("--- Начинаем обработку группы с порядком: {Order}. Задач: {Count} ---", group.Key, group.Count());
            
            await Parallel.ForEachAsync(group,
                new ParallelOptions { MaxDegreeOfParallelism = MaxParallelTasks, CancellationToken = cancellationToken },
                async (taskInfo, ct) =>
                {
                    try
                    {
                        await using var scope = scopeFactory.CreateAsyncScope();
                        var dataProcessor = scope.ServiceProvider.GetRequiredService<IDataImportProcessor>();
                        await dataProcessor.ProcessImportTaskAsync(taskInfo, ct);
                    }
                    catch (Exception ex)
                    {
                        logger.LogCritical(ex, "Критическая ошибка при обработке задачи для таблицы {TableTarget}.", taskInfo.TableTarget);
                        // Проброс остановит Parallel.ForEachAsync для ЭТОЙ группы и поднимется до try-catch в методе Import.
                        throw; 
                    }
                });
            
            logger.LogInformation("--- Завершена обработка группы с порядком: {Order} ---", group.Key);
        }
    }
}