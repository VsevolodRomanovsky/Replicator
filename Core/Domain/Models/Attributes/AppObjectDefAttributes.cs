namespace Domain.Models.Attributes;

/// <summary>
/// Контейнер для списка всех атрибутов AppObjectDef.
/// </summary>
public record AppObjectDefAttributes
{
    public List<AppObjectDefAttributesItem>? Attributes { get; init; } = [];
}