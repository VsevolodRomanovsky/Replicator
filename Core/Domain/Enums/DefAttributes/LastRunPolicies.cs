namespace Domain.Enums.DefAttributes;

public enum LastRunPolicies
{
    /// <summary>
    ///  Cохранение даты последнего экспорта даже при отсутствии записей
    /// </summary>
    StoreAlways, 
    /// <summary>
    ///  Cохранение только при наличии записей на экспорт
    /// </summary>
    StoreWhenRows
}