using Domain.Enums;
using Replicator.Rules.Abstractions.Context;

namespace Replicator.Rules.Abstractions.Providers;

public interface IAttributeContextProvider
{
    Task<IAttributeContext> GetAttributeContextAsync(DefTypes defType, CancellationToken cancellationToken);
}