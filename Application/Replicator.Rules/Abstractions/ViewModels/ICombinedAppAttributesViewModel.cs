using Replicator.Rules.Abstractions.DTOs;

namespace Replicator.Rules.Abstractions.ViewModels;

public interface ICombinedAppAttributesViewModel
{
    IEnumerable<IAttributeDto> AppObjectAttributes { get; }
    IEnumerable<IDefAttributeDto> AppObjectDefAttributes { get; }
    IEnumerable<IDefItemAttributeDto> AppObjectDefItemAttributes { get; }
}