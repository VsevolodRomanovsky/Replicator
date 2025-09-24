using Domain.Enums.DefAttributes;

namespace Replicator.Services.Query.Options;

public record QueryOptions
{
    /// <summary>
    /// Имя таблицы/сущности для запроса.
    /// </summary>
    public required string TableSource { get; init; }
    
    /// <summary>
    /// (Опционально) Список колонок для выборки (SELECT). Если null или пуст, выбираются все.
    /// </summary>
    public IEnumerable<string>? Columns { get; init; }
    
    /// <summary>
    /// (Опционально) Имя поля для фильтрации по дате.
    /// </summary>
    public string? DateFieldName { get; init; }
    
    /// <summary>
    /// (Опционально) Значение даты для фильтра. Используется, если DateFieldName не пуст.
    /// </summary>
    public DateTime RunDate { get; init; }
    
    /// <summary>
    /// (Опционально) Список ID департаментов для фильтрации.
    /// </summary>
    public long[]? DepartmentIds { get; init; }
    
    /// <summary>
    /// (Опционально) Текстовый SQL-фильтр.
    /// </summary>
    public string? GenericFilter { get; init; }
    
    /// <summary>
    /// Способ применения GenericFilter и DateFilter.
    /// </summary>
    public JoinApplyMethods FilterApplyMethod { get; init; } = JoinApplyMethods.JoinWithDefault;
    
    /// <summary>
    /// (Опционально) Количество записей, которые нужно пропустить (OFFSET).
    /// </summary>
    public int Skip { get; init; } = 0;
    
    /// <summary>
    /// (Опционально) Количество записей, которые нужно выбрать (LIMIT).
    /// </summary>
    public int Take { get; init; } = int.MaxValue; // По умолчанию - без ограничения
    
    /// <summary>
    /// Контекстные системные переменные.
    /// </summary>
    public ExportContext Context { get; init; } 
}