using Replicator.Dtos.Import;

namespace Replicator.Contracts.Services.Execution.Import;

/// <summary>
/// Определяет контракт для сервиса, отвечающего за поиск,
/// валидацию имен и сортировку файлов пакетов импорта.
/// </summary>
/// 
public interface IPackageFinderService
{
    /// <summary>
    /// Сканирует указанную директорию, находит все корректно именованные
    /// ZIP-архивы и возвращает их в виде отсортированного по времени списка.
    /// </summary>
    /// <param name="directoryPath">Путь к директории для сканирования (например, ImpPending).</param>
    /// <returns>Отсортированный по времени список информации о найденных пакетах.</returns>
    List<PackageToProcessInfo> FindAndSortPackages(string directoryPath);
}