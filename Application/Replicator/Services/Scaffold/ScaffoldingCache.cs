using Replicator.Contracts.Services.Execution.Scaffold;
using Replicator.Factories;

namespace Replicator.Services.Scaffold;

public class ScaffoldingCache: IScaffoldingCache
{
    private volatile ScaffoldingRecipe? _recipe;
    private readonly object _lock = new();
    
    public ScaffoldingRecipe? GetRecipe()
    {
        return _recipe;
    }

    public void SetRecipe(ScaffoldingRecipe recipe)
    {
        lock (_lock)
        {
            _recipe ??= recipe;
        }
    }
}