using Replicator.ViewModels.Topology;

namespace Replicator.Contracts.Providers;

/// <summary>
/// Определяет контракт для сервиса, предоставляющего топологию сайтов.
/// Предоставляет готовую к использованию модель иерархии сайтов.
/// </summary>
public interface ISiteTopologyProvider
{
    /// <summary>
    /// Асинхронно получает и возвращает полную топологию сайтов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>ViewModel с информацией о текущем сайте и его дочерних узлах.</returns>
    Task<SiteTopologyViewModel> GetTopologyAsync(CancellationToken cancellationToken);
}