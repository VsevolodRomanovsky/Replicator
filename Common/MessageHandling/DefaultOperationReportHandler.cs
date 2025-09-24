using Common.Base.OperationReport;

namespace MessageHandling;

public static class DefaultOperationReportHandler
{
    public static IOperationReportHandler CreateConsoleHandler()
    {
        return new OperationReportHandler(
            errorHandler: message => Console.WriteLine($"❌ {message}"),
            warningHandler: message => Console.WriteLine($"⚠️ {message}"),
            informationHandler: message => Console.WriteLine($"ℹ️ {message}"),
            verboseHandler: message => Console.WriteLine($"💬 {message}")
        );
    }
}