using Replicator.Rules.Abstractions.DTOs;
using Replicator.Rules.Abstractions.ViewModels;

namespace Replicator.Rules.ViewModels;

public record CombinedAppAttributesViewModel : ICombinedAppAttributesViewModel
{
    public IEnumerable<IAttributeDto> AppObjectAttributes { get; init; } = null!;
    public IEnumerable<IDefAttributeDto> AppObjectDefAttributes { get; init; } = null!;
    public IEnumerable<IDefItemAttributeDto> AppObjectDefItemAttributes { get; init; } = null!;
}