using MediatR;
using Replicator.Web.Console.ViewModels.Application;

namespace Replicator.Web.Console.Handlers.Application.Queries.GetApplications;

public record GetApplicationQuery: IRequest<ApplicationViewModel>;