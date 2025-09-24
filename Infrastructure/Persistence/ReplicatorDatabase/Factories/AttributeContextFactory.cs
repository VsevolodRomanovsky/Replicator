using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.Context;
using Replicator.Rules.Abstractions.Factories;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Factories;

public class AttributeContextFactory: IAttributeContextFactory
{
    public IAttributeContext Create(AppObjectAttributes appObjectAttributes, AppObjectDefAttributes appObjectDefAttributes, AppObjectDefItemAttributes appObjectDefItemAttributes)
    {
        return new AttributeContext(appObjectAttributes, appObjectDefAttributes, appObjectDefItemAttributes);
    }
}