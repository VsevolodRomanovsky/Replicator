namespace Domain.Enums.DefAttributes;

public enum FilterApplyMethods
{
    /// <summary>
    /// Добавление SQL-выражение из Generic_Join в выражение WHERE
    /// </summary>
    JoinWithDefault,
    /// <summary>
    /// Перезапись SQL-выражением из Generic_Join в выражение WHERE
    /// </summary>
    OverwriteDefault,
    /// <summary>
    /// Игнорирование SQL-выражения из Generic_Join
    /// </summary>
    UseDefault
}