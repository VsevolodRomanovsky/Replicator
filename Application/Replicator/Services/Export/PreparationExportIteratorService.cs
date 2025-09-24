using Domain.Enums;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Metadata;
using Replicator.Contracts.Providers;
using Replicator.Contracts.Services.Execution.Export;
using Replicator.Dtos.Export;
using Replicator.Rules.Abstractions.Providers;
using Replicator.Rules.Services;
using Replicator.Services.Query.Options;

namespace Replicator.Services.Export;

/// <summary>
/// Оркестратор-итератор, который обходит топологию сайтов и создает
/// конфигурации для экспорта с помощью специализированной фабрики.
/// </summary>
public class PreparationExportIteratorService(
    ISettingContextProvider settingProvider,
    ISiteTopologyProvider topologyProvider,
    IExportTasksFactory tasksFactory,
    IMetadataService metadataService, 
    IAttributeContextProvider attributeContextProvider) : IPreparationExportIteratorService
{
    public async Task<List<ExportConfiguration>> CreateAllConfigurationsAsync(CancellationToken cancellationToken)
    {
        var topology = await topologyProvider.GetTopologyAsync(cancellationToken);
        if (topology.DestinationSiteNodes.Count == 0)
        {
            return [];
        }
        
        // 1. Сначала получаем ОБЩИЙ список всех правил, доступных для экспорта
        var metadataViewModel = await metadataService.GetMetadataAsync(cancellationToken);
        var allExportableRules = metadataViewModel.PackageMetadataAttributes?.ToList() ?? new();

        if (allExportableRules.Count == 0)
        {
            return [];
        }
        
        var exportSettings = settingProvider.GetSettingContext().Settings;
        var allConfigurations = new List<ExportConfiguration>();
        var attributeInterpreter = new AttributeInterpreter(attributeContextProvider, DefTypes.Export);

        foreach (var destinationNode in topology.DestinationSiteNodes)
        {
            var exportContext = new ExportContext(topology.CurrentSiteNode, destinationNode);
            // 2. Передаем общий список правил в фабрику для фильтрации и создания задач
            var tasks = await tasksFactory.CreateAsync(exportContext, topology.CurrentSiteNode, destinationNode, allExportableRules, attributeInterpreter, cancellationToken);
            
            if (tasks.Count != 0)
            {
                allConfigurations.Add(new ExportConfiguration(
                    TempFolder: exportSettings.Folder.ExpTemp,
                    PendingFolder: exportSettings.Folder.ExpPending,
                    ArchiveFolder: exportSettings.Folder.ExpArchive,
                    Tasks: tasks,
                    AppGuid: topology.CurrentSiteNode.Application.ApplicationGuid,
                    SourceSiteCode: topology.CurrentSiteNode.AppSiteCode,
                    DestinationSiteCode: destinationNode.AppSiteCode
                ));
            }
        }
        return allConfigurations;
    }
}