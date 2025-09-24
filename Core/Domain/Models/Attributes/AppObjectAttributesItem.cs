using Domain.Enums.Attributes;

namespace Domain.Models.Attributes;

/// <summary>
/// Представляет строго типизированный набор атрибутов для одного AppObject.
/// </summary>
public record AppObjectAttributesItem
{
    // Boolean properties using BoolDirections (defaults to False)
    public BoolDirections Stamponexp { get; init; } = BoolDirections.True;
    public BoolDirections Parentversionbyguid { get; init; } = BoolDirections.True;
    public BoolDirections UseSmartFilter { get; init; } = BoolDirections.True;
    public BoolDirections TimeFilter { get; init; } = BoolDirections.True;
    public BoolDirections UbTimeFilter { get; init; } = BoolDirections.False;
    public BoolDirections InstFilter { get; init; } = BoolDirections.True;
    public BoolDirections Stamponimp { get; init; } = BoolDirections.True;
    public BoolDirections EncodeDept { get; init; } = BoolDirections.True;
    public BoolDirections HomogenousInstEncode { get; init; } = BoolDirections.True;
    public BoolDirections AutoHealingEnabled { get; init; } = BoolDirections.True;

    // Enum-typed properties with specific directions
    public InstFilterTypeDirections InstFilterType { get; init; } = InstFilterTypeDirections.Standard;
    public DefBehaviourDirections Defbehaviour1 { get; init; } = DefBehaviourDirections.Source;
    public DefBehaviourDirections Defbehaviour10 { get; init; } = DefBehaviourDirections.Source;
    public DefBehaviourDirections Defbehaviour100 { get; init; } = DefBehaviourDirections.Source;
    public DefDirections Defdirection1 { get; init; } = DefDirections.Down;
    public DefDirections Defdirection10 { get; init; } = DefDirections.Down;
    public DefDirections Defdirection100 { get; init; } = DefDirections.Down;

    public Guid ObjectId { get; init; } = Guid.Empty;
}