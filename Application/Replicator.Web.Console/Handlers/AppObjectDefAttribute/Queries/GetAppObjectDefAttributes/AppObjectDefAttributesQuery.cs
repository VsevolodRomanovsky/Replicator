using MediatR;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDefAttribute.Queries.GetAppObjectDefAttributes;

public class AppObjectDefAttributesQuery: IRequest<AppObjectDefAttributeViewModel>
{
    public Guid AppObjDefId { get; init; }
}