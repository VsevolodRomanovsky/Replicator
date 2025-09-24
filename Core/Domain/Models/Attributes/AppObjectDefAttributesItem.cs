using Domain.Enums.Attributes;
using Domain.Enums.DefAttributes;

namespace Domain.Models.Attributes;

/// <summary>
/// Представляет строго типизированный набор атрибутов для одного AppObjectDef.
/// </summary>
public record AppObjectDefAttributesItem
{
    // Enum-typed properties
    public DfTypes DfType { get; init; } = DfTypes.U;
    public SelFieldMethods SelFieldMethod { get; init; } = SelFieldMethods.AllExceptExcluded;
    public LastRunPolicies LastRunPolicy { get; init; } = LastRunPolicies.StoreAlways;
    public FirstRunDateCalcs FirstRunDateCalc { get; init; } = FirstRunDateCalcs.ByDefault;
    public JoinApplyMethods JoinApplyMethod { get; init; } = JoinApplyMethods.JoinWithDefault;
    public FilterApplyMethods FilterApplyMethod { get; init; } = FilterApplyMethods.JoinWithDefault;

    // Boolean properties using BoolDirections
    public BoolDirections IncludePk { get; init; } = BoolDirections.False;
    public BoolDirections SkipWhenNotExist { get; init; } = BoolDirections.False;
    public BoolDirections IsBlobSource { get; init; } = BoolDirections.False;
    public BoolDirections Distinct { get; init; } = BoolDirections.False;

    // String properties
    public string TableSource { get; init; } = string.Empty;
    public string GenericFilter { get; init; } = string.Empty;
    public string GenericJoin { get; init; } = string.Empty;
    public string TableTarget { get; init; } = string.Empty;
    public string UpdateMethod { get; init; } = string.Empty;
    public string SearchItem { get; init; } = string.Empty;

    // Integer property
    public int CommitEvery { get; init; } = 0;
    
    //Order Number 
    public decimal Order { get; init; } = 0;
    public Guid ObjectId { get; set; } = Guid.Empty;
}