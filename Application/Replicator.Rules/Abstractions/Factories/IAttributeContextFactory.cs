using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.Context;


namespace Replicator.Rules.Abstractions.Factories;

public interface IAttributeContextFactory
{
    IAttributeContext Create(AppObjectAttributes appObjectAttributes, AppObjectDefAttributes appObjectDefAttributes, AppObjectDefItemAttributes  appObjectDefItemAttributes);
}