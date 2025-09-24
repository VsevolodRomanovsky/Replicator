namespace Domain.Enums.DefAttributes;

public enum DfTypes
{
    /// <summary>
    /// * Unknown: неизвестный тип
    /// </summary>
    U,
    /// <summary>
    /// Normal: файлы, созданные стандартным импортом и экспортом
    /// </summary>
    N,
    /// <summary>
    /// Sync: файлы, созданные автоматическими или ручными запросами на повторную отправку
    /// </summary>
    S
}