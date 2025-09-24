using MediatR;
using AppObjectsViewModel = Replicator.Web.Console.ViewModels.Objects.AppObjectsViewModel;

namespace Replicator.Web.Console.Handlers.AppObject.Queries.GetAppObjects;

public class GetAppObjectsQuery: IRequest<AppObjectsViewModel>
{
    public Guid ApplicationId { get; set; }
}