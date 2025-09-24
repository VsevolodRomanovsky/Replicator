using Replicator.Dtos.Import;

namespace Replicator.Contracts.Services.Execution.Import;

public interface IPreparationImportService
{
    /// <summary>
    /// Находит все пакеты для импорта и асинхронно возвращает
    /// по одной конфигурации (ImportConfiguration) для каждого пакета.
    /// </summary>
    IAsyncEnumerable<ImportConfiguration> PrepareAsync(CancellationToken cancellationToken);
}