using Domain.Models;
using Domain.Models.Topology;
using Microsoft.EntityFrameworkCore;
using Replicator.Contracts.Repositories.Replicator;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories;

public class TopologyRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : ITopologyRepository
{
    public async Task<IEnumerable<SiteTopologyNode>> GetSiteTopologyAsync(CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = 
            // Начинаем с ApplicationSites
            from aps in context.ApplicationSites
            
            // INNER JOIN к Sites
            join s in context.Sites on aps.SiteId equals s.SiteId
            
            // INNER JOIN к Applications
            join app in context.Applications on aps.ApplicationId equals app.ApplicationId
            
            // LEFT JOIN к CurrentSite.
            // Используем стандартный для EF Core паттерн GroupJoin + SelectMany + DefaultIfEmpty.
            join cs in context.CurrentSites on s.SiteId equals cs.SiteId into csGroup
            from cs in csGroup.DefaultIfEmpty()

            // Применяем все условия фильтрации ПОСЛЕ объединения.
            where aps.Status == 0 && s.Status == 0 && app.Status == 0

            // Проецируем результат в нашу модель.
            select new SiteTopologyNode
            {
                AppSiteId = aps.AppSiteId,
                SiteId = s.SiteId,
                ApplicationId = app.ApplicationId,
                ParentAppSiteId = aps.ParentAppSiteId,
                AppSiteCode = aps.Appsitecode,
                SiteName = s.SiteName,
                ApplicationGuid = app.Guid,
                ApplicationName = app.Name,
                IsCurrentSite = (cs != null)
            };
        
        return await query.ToListAsync(cancellationToken);
    }
}