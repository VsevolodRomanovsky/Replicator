namespace Common.Base.OperationReport;

/// <summary>
///     Используется для обработки зарегистрированной активности.
/// </summary>
public interface IOperationReportHandler
{
    /// <summary>
    ///     Получает версию контракта этого обработчика.
    /// </summary>
    /// <value> Версия контракта этого обработчика. </value>
    int Version { get; }

    /// <summary>
    ///     Вызывается, когда сообщается об ошибке.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    void OnError(string message);

    /// <summary>
    ///     Вызывается, когда сообщается о предупреждении.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    void OnWarning(string message);

    /// <summary>
    ///     Вызывается, когда сообщается информация.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    void OnInformation(string message);

    /// <summary>
    ///     Вызывается, когда сообщается подробная информация.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    void OnVerbose(string message);
}