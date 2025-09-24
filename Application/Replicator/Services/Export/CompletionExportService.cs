using Microsoft.Extensions.Logging;
using Replicator.Contracts.Metadata;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Dtos.Export;
using Replicator.ViewModels;
using Replicator.ViewModels.ObjectAttribute;

namespace Replicator.Services.Export;

/// <summary>
/// Реализует финальный этап жизненного цикла экспорта для ОДНОГО конкретного пакета.
/// Отвечает за создание compose.json, обновление метаданных и передачу пакета дистрибьютору.
/// </summary>
public class CompletionExportService(
    IJsonComposeExporter jsonComposeExporter,
    IMetadataUpdater metadataUpdater, 
    IPackageDistributor packageDistributor,
    ILogger<CompletionExportService> logger) : ICompletionExportService
{
    public async Task CompleteExportAsync(ExportCompletionInfo info, CancellationToken cancellationToken)
    {
        logger.LogInformation("Этап 3: Завершение экспорта для пакета -> {DestinationSiteCode}...", info.DestinationSiteCode);
        
        // 3.1. Создание compose.json
        var composeViewModel = new AmsrComposeViewModel
        {
            // Уникальный ID для этого конкретного пакета.
            GuidPackageGuid = Guid.NewGuid(),

            AppCode = info.AppGuid,
            SourceSite = info.SourceSiteCode, 
            DestinationSite = info.DestinationSiteCode,
            AmsrComposeItems = info.ComposeItems.ToList()
        };
        
        // Сохраняем compose.json в уникальную временную папку пакета.
        var composeFilePath = Path.Combine(info.TempFolderForPackage, "compose.json");
        await jsonComposeExporter.SaveComposeAsync(composeViewModel, composeFilePath);
        logger.LogInformation("Файл compose.json успешно создан в: {Path}", composeFilePath);

        // 3.2. Обновление метаданных времени последнего запуска.
        // DTO в `info.UpdatedMetadata` уже содержат правильный `DestinationSite`,
        // поэтому эта логика остается валидной.
        var metadataToUpdate = new PackageMetadataAttributesViewModel { PackageMetadataAttributes = info.UpdatedMetadata.ToList() };
        await metadataUpdater.UpdateLastExportRunDateAsync(metadataToUpdate, cancellationToken);
        logger.LogInformation("Метаданные времени последнего запуска обновлены для {Count} правил в пакете.", info.UpdatedMetadata.Count());
        
        // 3.3. Архивация и распространение пакета.
        // Делегируем всю работу дистрибьютору, который теперь сам знает, как именовать файл.
        await packageDistributor.DistributeAsync(info);
        
        logger.LogInformation("Процесс экспорта и размещения пакета для сайта {DestinationSiteCode} успешно завершен.", info.DestinationSiteCode);
    }
}