using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Replicator.Contracts.Services.Execution;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Contracts.Services.Execution.Settings;
using Replicator.Dtos.Export;

namespace Replicator.Services;

/// <summary>
/// Оркестрирует процесс экспорта данных. Обрабатывает каждую конфигурацию экспорта
/// (для каждого сайта-получателя) как отдельный, независимый пакет.
/// </summary>
public class ExportService(
    IServiceScopeFactory scopeFactory,
    IPreparationExportService preparationService,
    ICompletionExportService сompletionExportService, 
    IDirectoryManager directoryManager,
    ILogger<ExportService> logger) : IExportService
{
    private const int MaxParallelTasksPerPackage  = 5;
    

    /// <summary>
    /// Запускает полный цикл экспорта данных.
    /// </summary>
    public async Task Export(CancellationToken cancellationToken)
    {
        logger.LogInformation("Запуск процесса экспорта...");
        
        var exportTimestamp = DateTime.UtcNow;
        
        // 1. ПОДГОТОВКА: Получаем список всех пакетов, которые нужно создать.
        var configurations = await preparationService.PrepareExportAsync(cancellationToken);
        if (!configurations.Any())
        {
            logger.LogInformation("Нет задач для экспорта. Работа завершена.");
            return;
        }
        logger.LogInformation("Обнаружено {Count} пакетов для формирования.", configurations.Count);
        
        // 2. ИТЕРАЦИЯ ПО ПАКЕТАМ: Обрабатываем каждый пакет (для каждого сайта-получателя) последовательно.
        foreach (var config in configurations)
        {
            // Уникальная временная папка для каждого пакета, чтобы избежать конфликтов файлов.
            var tempFolderForPackage = directoryManager.CreatePackageTempFolder(config.DestinationSiteCode);
            
            logger.LogInformation("--- Начало обработки пакета для сайта: {DestinationSiteCode} ---", config.DestinationSiteCode);
            var packageTimestamp = DateTime.UtcNow;
            
            try
            {
                // 3. ПАРАЛЛЕЛЬНОЕ ВЫПОЛНЕНИЕ ЗАДАЧ ВНУТРИ ПАКЕТА
                var results = await ProcessTasksInParallelAsync(config.Tasks, tempFolderForPackage, cancellationToken);
                
                // 4. ЗАВЕРШЕНИЕ ДЛЯ КОНКРЕТНОГО ПАКЕТА
                if (results.IsEmpty)
                {
                    logger.LogWarning("Ни одна таблица не содержала данных для экспорта в пакете для {DestinationSiteCode}. Пакет не будет создан.", config.DestinationSiteCode);
                    continue; // Переходим к следующему пакету
                }
                
                var completionInfo = new ExportCompletionInfo(
                    tempFolderForPackage,
                    config.ArchiveFolder,
                    config.PendingFolder,
                    config.AppGuid,
                    config.SourceSiteCode,
                    config.DestinationSiteCode,
                    packageTimestamp,
                    results.Select(r => r.ComposeItem),
                    results.Select(r => r.UpdatedMetadata)
                );
                
                await сompletionExportService.CompleteExportAsync(completionInfo, cancellationToken);
                logger.LogInformation("--- Пакет для сайта {DestinationSiteCode} успешно сформирован и размещен. ---", config.DestinationSiteCode);
            }
            catch (Exception ex)
            {
                // Изолируем ошибку в рамках одного пакета. Логируем, но не останавливаем весь экспорт.
                logger.LogCritical(ex, "КРИТИЧЕСКАЯ ОШИБКА при обработке пакета для сайта {DestinationSiteCode}. Этот пакет будет пропущен.", config.DestinationSiteCode);
            }
        }
    }

    /// <summary>
    /// Выполняет параллельную обработку задач для одного пакета.
    /// </summary>
    private async Task<ConcurrentBag<ExportResultTable>> ProcessTasksInParallelAsync(
        IReadOnlyList<ExportTaskInfo> tasks,
        string tempFolderForPackage,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Параллельная обработка {TasksCount} таблиц в пакете...", tasks.Count);
        
        var results = new ConcurrentBag<ExportResultTable>();
        var exceptions = new ConcurrentQueue<Exception>();
        
        using var semaphore = new SemaphoreSlim(MaxParallelTasksPerPackage);

        var exportTasks = tasks.Select(async taskInfo =>
        {
            await semaphore.WaitAsync(cancellationToken);

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var tableProcessor = scope.ServiceProvider.GetRequiredService<IDataExportProcessor>();

                // Передаем уникальную временную папку для этого пакета
                var result = await tableProcessor.ProcessTableAsync(taskInfo, tempFolderForPackage, cancellationToken);
                if (result != null)
                {
                    results.Add(result);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при обработке таблицы {TableSource}", taskInfo.TableSource);
                exceptions.Enqueue(ex);
            }
            finally
            {
                semaphore.Release();
            }
        });
        
        await Task.WhenAll(exportTasks);
        
        if (!exceptions.IsEmpty)
        {
            // Если была хотя бы одна ошибка в задачах, считаем ВЕСЬ ПАКЕТ проваленным.
            throw new AggregateException($"Одна или несколько задач в пакете завершились с ошибкой.", exceptions);
        }

        return results;
    }
}