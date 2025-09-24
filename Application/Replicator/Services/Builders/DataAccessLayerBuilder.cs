using Application.Base.Services.Contracts;
using Replicator.Contracts.Services;
using Replicator.Contracts.Services.Execution.Scaffold;
using Replicator.Models;
using Scaffolding;

namespace Replicator.Services.Builders;

public class DataAccessLayerBuilder: IChainService<ScaffoldingSettings, ScaffoldingResult>
{
    private readonly IEnumerable<IScaffoldingChainService> _services;
    private IChainService<ScaffoldingSettings, ScaffoldingResult>? _firstService;
    
    public DataAccessLayerBuilder(IEnumerable<IScaffoldingChainService> services)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));;
        BuildChain();
    }
    
    public void SetNext(IChainService<ScaffoldingSettings, ScaffoldingResult> nextService)
    {
        
    }

    public ScaffoldingResult  Execute(ScaffoldingSettings settings)
    {
        return _firstService?.Execute(settings)?? throw new InvalidOperationException("No services in the chain.");;
    }
    
    private void BuildChain()
    {
        IChainService<ScaffoldingSettings, ScaffoldingResult>? previousService = null;

        foreach (var service in _services)
        {
            if (previousService != null)
            {
                previousService.SetNext(service);
            }
            else
            {
                _firstService = service;
            }

            previousService = service;
        }
    }
}