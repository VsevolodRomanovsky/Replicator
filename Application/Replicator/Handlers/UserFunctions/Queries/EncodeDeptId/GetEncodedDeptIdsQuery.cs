using MediatR;
using Replicator.ViewModels.UserFunction;

namespace Replicator.Handlers.UserFunctions.Queries.EncodeDeptId;

public record GetEncodedDeptIdsQuery : IRequest<EncodedDeptIdsViewModel>
{
    public required string TableName { get; init; }
    public required string ColumnName { get; init; }
}