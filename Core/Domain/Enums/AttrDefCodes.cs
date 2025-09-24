namespace Domain.Enums;

/// <summary>
/// Перечисление кодов атрибутов, применяемых к сущности AppObjectDef.
/// Определяет технические параметры правила, такие как источник, фильтры и т.д.
/// </summary>
public enum AttrDefCodes
{
    /// <summary>
    ///  Normal: файлы, созданные стандартным импортом и экспортом
    ///  Sync: файлы, созданные автоматическими или ручными запросами на повторную отправку
    ///  Unknown: неизвестный тип
    /// </summary>
    DfType = 1,
    /// <summary>
    /// Экспортруемая таблица
    /// </summary>
    TableSource,
    /// <summary>
    /// Экспорт всех полей, кроме исключенных (AllExceptExcluded) ИЛИ Экспорт только выбранных полей (OnlySelected)
    /// </summary>
    SelFieldMethod,
    /// <summary>
    /// Исключение поля PrimaryKey из списка полей во время экспорта (False). При этом одно из полей при импорте должен быть установлен в UseAsKey
    /// </summary>
    IncludePk,
    /// <summary>
    /// Пропуск правила при отсутствии файла данных во время экспорта/импорта
    /// </summary>
    SkipWhenNotExist,
    /// <summary>
    /// Ограничение blob-данных по дате последней репликации (LastUpdatedBlob)
    /// </summary>
    IsBlobSource,
    /// <summary>
    /// Сохранение даты последнего экспорта:
    /// StoreAlways: сохранение даты последнего экспорта даже при отсутствии записей
    /// StoreWhenRows: сохранение только при наличии записей на экспорт
    /// </summary>
    LastRunPolicy,
    /// <summary>
    /// Расчет первой даты экспорта
    /// ByDefault: все данные экспортируются
    /// MaxSourcesRunDate: выбор максимальной даты среди всех правил на экспорт
    /// MinSourcesRunDate: выбор минимальной даты среди всех правил на экспорт
    /// </summary>
    FirstRunDateCalc,
    /// <summary>
    /// JoinWithDefault: добавление SQL-выражение из Generic_Join в выражение FROM
    /// OverwriteDefault: перезапись SQL-выражением из Generic_Join в выражение FROM 
    /// UseDefault: игнорирование SQL-выражения из Generic_Join
    /// </summary>
    JoinApplyMethod,
    /// <summary>
    /// JoinWithDefault: добавление SQL-выражение из Generic_Join в выражение WHERE
    /// OverwriteDefault: перезапись SQL-выражением из Generic_Join в выражение WHERE 
    /// UseDefault: игнорирование SQL-выражения из Generic_Join
    /// </summary>
    FilterApplyMethod,
    /// <summary>
    /// Экспорт только уникальных значений
    /// </summary>
    Distinct,
    /// <summary>
    /// SQL-выражение для блока WHERE
    /// </summary>
    GenericFilter,
    /// <summary>
    /// SQL-выражение для блока JOIN
    /// </summary>
    GenericJoin,
    /// <summary>
    ///  Импортируемая таблица
    /// </summary>
    TableTarget,
    /// <summary>
    /// 
    /// </summary>
    UpdateMethod,
    /// <summary>
    /// 
    /// </summary>
    CommitEvery,
    /// <summary>
    /// 
    /// </summary>
    SearchItem,
    Order
}