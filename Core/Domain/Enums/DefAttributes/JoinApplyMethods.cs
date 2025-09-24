namespace Domain.Enums.DefAttributes;

public enum JoinApplyMethods
{
    /// <summary>
    /// Добавление SQL-выражение из Generic_Join в выражение FROM
    /// </summary>
    JoinWithDefault,
    /// <summary>
    ///  Презапись SQL-выражением из Generic_Join в выражение FROM 
    /// </summary>
    OverwriteDefault, 
    /// <summary>
    /// Игнорирование SQL-выражения из Generic_Join
    /// </summary>
    UseDefault
}