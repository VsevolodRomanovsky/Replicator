namespace Domain.Enums.DefAttributes;

public enum FirstRunDateCalcs
{
    /// <summary>
    /// Все данные экспортируются
    /// </summary>
    ByDefault,
    /// <summary>
    /// Выбор максимальной даты среди всех правил на экспорт
    /// </summary>
    MaxSourcesRunDate,
    /// <summary>
    /// Выбор минимальной даты среди всех правил на экспорт
    /// </summary>
    MinSourcesRunDate
}