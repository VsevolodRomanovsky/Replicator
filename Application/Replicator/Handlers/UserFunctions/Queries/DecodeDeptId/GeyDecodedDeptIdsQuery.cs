using MediatR;
using Replicator.ViewModels.UserFunction;

namespace Replicator.Handlers.UserFunctions.Queries.DecodeDeptId;

public class GeyDecodedDeptIdsQuery: IRequest<DecodedDeptViewModel>
{
    public required List<string> EncodedDeptIds { get; init; }
    public required string TableName { get; set; }
}