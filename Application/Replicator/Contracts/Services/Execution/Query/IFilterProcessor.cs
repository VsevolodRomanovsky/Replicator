using Replicator.Services.Query.Options;

namespace Replicator.Contracts.Services.Execution.Query;

public interface IFilterProcessor
{
    (string ProcessedFilter, object[] Parameters) Process(string? genericFilter, ExportContext context);
}