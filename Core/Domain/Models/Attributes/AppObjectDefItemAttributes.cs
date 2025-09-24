namespace Domain.Models.Attributes;

/// <summary>
/// Контейнер для списка всех атрибутов AppObjectDefItemAttribute.
/// </summary>
public record AppObjectDefItemAttributes
{
    public List<AppObjectDefItemAttributesItem>? Attributes { get; init; } = [];
}