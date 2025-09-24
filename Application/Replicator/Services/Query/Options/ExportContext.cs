using Replicator.Dtos.Topology;

namespace Replicator.Services.Query.Options;

/// <summary>
/// Хранит контекстные системные переменные для одного пакета экспорта.
/// </summary>
public class ExportContext(SiteNodeDto sourceNode, SiteNodeDto destinationNode)
{
    private readonly Dictionary<string, object> _variables = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Site.Source.AppSiteID"] = sourceNode.AppSiteId,
        ["Site.Source.Code"] = sourceNode.AppSiteCode,
        ["Site.Source.ID"] = sourceNode.SiteId,
        ["Site.Source.Name"] = sourceNode.SiteName,
            
        ["Site.Target.AppSiteID"] = destinationNode.AppSiteId,
        ["Site.Target.Code"] = destinationNode.AppSiteCode,
        ["Site.Target.ID"] = destinationNode.SiteId,
        ["Site.Target.Name"] = destinationNode.SiteName
    };

    // Инициализируем словарь со всеми переменными и их значениями.

    public bool TryGetVariable(string name, out object? value)
    {
        return _variables.TryGetValue(name, out value);
    }
}