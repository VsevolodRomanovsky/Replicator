using Replicator.CommandLine.Dto;

namespace Replicator.CommandLine.Contracts;

public interface IUserInput
{
    string GetUsername();
    PasswordInputResult GetPassword(bool allowReset = false);
}