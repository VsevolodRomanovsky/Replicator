using MediatR;
using Replicator.Rules.Abstractions.ViewModels;

namespace Replicator.Rules.Features.GetCombinedAttributes;

public class GetCombinedAppAttributesQuery : IRequest<ICombinedAppAttributesViewModel>
{
    public int DefType { get; set; }
    public string? AppObjectGuid { get; set; }
    public string? AppObjectDefGuid { get; set; }
}