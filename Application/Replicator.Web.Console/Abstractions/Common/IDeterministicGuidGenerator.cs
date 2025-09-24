namespace Replicator.Web.Console.Abstractions.Common;

public interface IDeterministicGuidGenerator
{
    Guid Create(Guid objectTreeId, Guid objectId);
}