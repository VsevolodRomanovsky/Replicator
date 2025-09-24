namespace Domain.Enums;

public enum AttrDefItemCodes
{
	/// <summary>
	/// Алиас для поля 
	/// </summary>	
    Alias,
    /// <summary>
    /// Поле в импортируемой таблице
    /// </summary>
    Column,
    /// <summary>
    /// Exclude - исключить столбец из процесса импорта
    /// Include - включить столбец в процесс импорта
    /// Stamp - записать конкретное значение в поле
    /// </summary>
    FieldAction,
    /// <summary>
    /// Только Добавление (Insert)
    /// Только Изменение(Update)
    /// Добавление или Изменение поля при импорте(InsertAndUpdate)
    /// </summary>
    FieldMapAction,
    /// <summary>
    /// Альтернативное название поля
    /// </summary>
    ItemName,
    /// <summary>
    /// SQL-выражение или значение при импорте
    /// </summary>
    GenericField,
    /// <summary>
    /// SQL-выражение или значение при экспорте
    /// </summary>
    GenericValue
}