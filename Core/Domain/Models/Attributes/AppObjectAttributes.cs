namespace Domain.Models.Attributes;

/// <summary>
/// Контейнер для списка всех атрибутов AppObject.
/// </summary>
public record AppObjectAttributes
{
    public List<AppObjectAttributesItem>? Attributes { get; init; } = [];
}