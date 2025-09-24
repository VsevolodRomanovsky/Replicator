using MediatR;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDef;

public class GetAppObjectsDefQuery: IRequest<AppObjectsDefViewModel>
{
    public Guid ObjectId { get; set; }
}