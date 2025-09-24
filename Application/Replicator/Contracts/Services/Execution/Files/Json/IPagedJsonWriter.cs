namespace Replicator.Contracts.Services.Execution.Files.Json;

/// <summary>
/// Управляет потоковой записью одного JSON-файла.
/// Экземпляр предназначен для однократного использования через 'await using'.
/// </summary>
public interface IPagedJsonWriter : IAsyncDisposable
{
    /// <summary>
    /// Асинхронно записывает страницу данных в массив "Data".
    /// </summary>
    Task WritePageAsync(IEnumerable<Dictionary<string, object?>> dataPage);
    
    /// <summary>
    /// Общее количество записанных строк.
    /// </summary>
    int TotalRowsWritten { get; }
}