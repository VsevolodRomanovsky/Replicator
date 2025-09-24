using MediatR;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplicationDetail
{
    public class GetApplicationDetailQuery : IRequest<ApplicationDetailViewModel>
    {
        public Guid ApplicationId { get; set; }
    }
}
