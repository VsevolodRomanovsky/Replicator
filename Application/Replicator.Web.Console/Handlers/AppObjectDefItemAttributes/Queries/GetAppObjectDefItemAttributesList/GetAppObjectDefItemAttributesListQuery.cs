using MediatR;
using Replicator.Web.Console.ViewModels.Objects;

namespace Replicator.Web.Console.Handlers.AppObjectDefItemAttributes.Queries.GetAppObjectDefItemAttributesList
{
    public class GetAppObjectDefItemAttributesListQuery : IRequest<AppObjectDefItemAttributesListViewModel>
    {
        public Guid AppObjDefId { get; init; }
    }
}
