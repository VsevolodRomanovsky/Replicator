using MediatR;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplicationList;

public record GetApplicationListQuery: IRequest<ApplicationListViewModel>;