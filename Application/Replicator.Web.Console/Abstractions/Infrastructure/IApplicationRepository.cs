namespace Replicator.Web.Console.Abstractions.Infrastructure;

public interface IApplicationRepository
{
    Task<IEnumerable<Domain.Entities.Replicator.Application>> GetApplicationsAsync( CancellationToken cancellationToken);
    Task<Domain.Entities.Replicator.Application> GetApplicationAsync(Guid applicationId,CancellationToken cancellationToken);
    Task CreateApplicationAsync(
    Domain.Entities.Replicator.Application application, CancellationToken cancellationToken);
    Task DeleteApplicationAsync(Guid applicationId, CancellationToken cancellationToken);
}