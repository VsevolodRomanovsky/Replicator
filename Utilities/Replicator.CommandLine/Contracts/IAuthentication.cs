namespace Replicator.CommandLine.Contracts;

public interface IAuthentication
{
    Task<bool> AuthenticateUserAsync();
}