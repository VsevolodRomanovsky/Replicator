using Application.Base.Services.Contracts;
using Replicator.Models;
using Scaffolding;

namespace Replicator.Contracts.Services.Execution.Scaffold;

public interface IScaffoldingChainService: IChainService<ScaffoldingSettings, ScaffoldingResult>
{
}