using Replicator.Dtos.Attributes;
using Replicator.Dtos.Export;
using Replicator.Dtos.Topology;
using Replicator.Rules.Abstractions.Services;
using Replicator.Services.Query.Options;

namespace Replicator.Contracts.Factories;

public interface IExportTasksFactory
{
    Task<List<ExportTaskInfo>> CreateAsync(
        ExportContext context,
        SiteNodeDto sourceNode,
        SiteNodeDto destinationNode,
        IReadOnlyList<PackageMetadataAttributesDto> allExportableRules, 
        IAttributeInterpreter attributeInterpreter,
        CancellationToken cancellationToken);
}