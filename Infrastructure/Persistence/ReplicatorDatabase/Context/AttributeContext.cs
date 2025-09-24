using Domain.Models.Attributes;
using Replicator.Rules.Abstractions.Context;


namespace ReplicatorDatabase.Context;

/// <summary>
/// Конкретная реализация контекста атрибутов.
/// </summary>
public class AttributeContext(
    AppObjectAttributes appObjectAttributes,
    AppObjectDefAttributes appObjectDefAttributes,
    AppObjectDefItemAttributes appObjectDefItemAttributes)
    : IAttributeContext
{
    public AppObjectAttributes AppObjectAttributes { get; } = appObjectAttributes ?? throw new ArgumentNullException(nameof(appObjectAttributes));
    public AppObjectDefAttributes AppObjectDefAttributes { get; init; } = appObjectDefAttributes ?? throw new ArgumentNullException(nameof(appObjectDefAttributes));
    public AppObjectDefItemAttributes AppObjectDefItemAttributes { get; init; } = appObjectDefItemAttributes ?? throw new ArgumentNullException(nameof(appObjectDefItemAttributes));
}