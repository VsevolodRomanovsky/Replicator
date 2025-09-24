using MediatR;
using Replicator.ViewModels.Departments;

namespace Replicator.Handlers.UserFunctions.Queries.GetDestDepts;

public record GetDestDeptsQuery : IRequest<DestDeptsViewModel>
{
    public required string[] TargetSiteList { get; init; }
    public required string TableName { get; init; }
    
}