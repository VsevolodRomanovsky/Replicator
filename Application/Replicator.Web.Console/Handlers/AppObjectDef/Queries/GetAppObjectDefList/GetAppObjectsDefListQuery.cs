using MediatR;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDef.Queries.GetAppObjectDefList
{
    public class GetAppObjectsDefListQuery : IRequest<AppObjectsDefListViewModel>
    {
        public Guid ObjectId { get; set; }
    }
}
