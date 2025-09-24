using Replicator.Factories;

namespace Replicator.Contracts.Services.Execution.Scaffold;

public interface IScaffoldingCache
{
    ScaffoldingRecipe? GetRecipe();
    void SetRecipe(ScaffoldingRecipe recipe);
}