namespace Common.Base.OperationReport;

/// <summary>
///     Используется для обработки зарегистрированной активности.
/// </summary>
public class OperationReportHandler : IOperationReportHandler
{
    private readonly Action<string>? _errorHandler;
    private readonly Action<string>? _warningHandler;
    private readonly Action<string>? _informationHandler;
    private readonly Action<string>? _verboseHandler;

    /// <summary>
    ///     Получает версию контракта этого обработчика.
    /// </summary>
    /// <value> Версия контракта этого обработчика. </value>
    public virtual int Version => 0;

    /// <summary>
    ///     Инициализирует новый экземпляр класса <see cref="OperationReportHandler" />.
    /// </summary>
    /// <param name="errorHandler">Обратный вызов для <see cref="OnError(string)" />.</param>
    /// <param name="warningHandler">Обратный вызов для <see cref="OnWarning(string)" />.</param>
    /// <param name="informationHandler">Обратный вызов для <see cref="OnInformation(string)" />.</param>
    /// <param name="verboseHandler">Обратный вызов для <see cref="OnVerbose(string)" />.</param>
    public OperationReportHandler(
        Action<string>? errorHandler = null,
        Action<string>? warningHandler = null,
        Action<string>? informationHandler = null,
        Action<string>? verboseHandler = null)
    {
        _errorHandler = errorHandler;
        _warningHandler = warningHandler;
        _informationHandler = informationHandler;
        _verboseHandler = verboseHandler;
    }

    /// <summary>
    ///     Вызывается, когда зарегистрирована ошибка.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    public virtual void OnError(string message)
        => _errorHandler?.Invoke(message);

    /// <summary>
    ///     Вызывается, когда зарегистрировано предупреждение.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    public virtual void OnWarning(string message)
        => _warningHandler?.Invoke(message);

    /// <summary>
    ///     Вызывается, когда зарегистрирована информация.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    public virtual void OnInformation(string message)
        => _informationHandler?.Invoke(message);

    /// <summary>
    ///     Вызывается, когда зарегистрирована подробная информация.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    public virtual void OnVerbose(string message)
        => _verboseHandler?.Invoke(message);
}