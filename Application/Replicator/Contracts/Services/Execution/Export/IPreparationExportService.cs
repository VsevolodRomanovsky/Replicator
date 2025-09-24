using Replicator.Dtos.Export;

namespace Replicator.Contracts.Services.Execution.Export;

public interface IPreparationExportService
{
    /// <summary>
    /// Готовит список конфигураций для экспорта, по одной на каждый
    /// сайт-получатель с действующими подписками.
    /// </summary>
    /// <returns>Список из нуля или более конфигураций для экспорта.</returns>
    Task<List<ExportConfiguration>> PrepareExportAsync(CancellationToken cancellationToken);
}