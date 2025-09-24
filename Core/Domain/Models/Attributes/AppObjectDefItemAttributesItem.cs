using Domain.Enums.DefAttributesItems;

namespace Domain.Models.Attributes;

/// <summary>
/// Представляет строго типизированный набор атрибутов для одного AppObjectDefItemAttribute.
/// </summary>
public record AppObjectDefItemAttributesItem
{
    // Enum-typed properties
    public FieldActions? FieldAction { get; init; }
    public FieldMapActions? FieldMapAction { get; init; }
    
    // String properties
    public string Column { get; init; } = string.Empty;
    public string ItemName { get; init; } = string.Empty;
    public string Alias { get; init; } = string.Empty;
    public string GenericField { get; init; } = string.Empty;
    public string GenericValue { get; init; } = string.Empty;
    
    public Guid ObjectId { get; set; } = Guid.Empty;
    public Guid AppObjDefItemId { get; set; } = Guid.Empty;
}