namespace Domain.Models.Topology; // Или другое подходящее место, например, Replicator.Models

/// <summary>
/// Представляет "плоский" узел из иерархии сайтов, 
/// содержащий объединенные данные из таблиц ApplicationSite, Site и Application.
/// Используется для передачи данных из репозитория в сервисный слой.
/// </summary>
public class SiteTopologyNode
{
    // Поля из ApplicationSite
    public Guid AppSiteId { get; init; }
    public Guid ApplicationId { get; init; }
    public Guid? ParentAppSiteId { get; init; }
    public required string AppSiteCode { get; init; }
    // Поля из Site
    public Guid SiteId { get; init; }
    public required string SiteName { get; init; }
    // Поля из Application
    public required string ApplicationGuid { get; init; }
    public required string ApplicationName { get; init; }
    
    public bool IsCurrentSite { get; init; } 
}