using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using Replicator.Rules.Abstractions.Infrastructure;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Attributes;

public class AppObjectAttributesRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory)
    : IAppObjectAttributesRepository
{
    public async Task<IEnumerable<AppObjectAttribute>> GetAppObjectAttributesAsync(CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        try
        {
            return await context.AppObjects
                .Join(
                    context.AppObjectAttributes,
                    appObject => appObject.ObjectId,
                    appObjectAttribute => appObjectAttribute.ObjectId,
                    (appObject, appObjectAttribute) => new { appObject, appObjectAttribute }
                )
                .Join(
                    context.AppObjectInstallations,
                    prev => prev.appObject.ObjectId,
                    appObjectInstallation => appObjectInstallation.ObjectId,
                    (prev, appObjectInstallation) => new { prev.appObject, prev.appObjectAttribute, appObjectInstallation }
                )
                .Join(
                    context.ApplicationSites,
                    prev => prev.appObjectInstallation.AppSiteId,
                    applicationSite => applicationSite.AppSiteId,
                    (prev, applicationSite) => new { prev.appObject, prev.appObjectAttribute, prev.appObjectInstallation, applicationSite }
                )
                .Join(
                    context.Sites,
                    prev => prev.applicationSite.SiteId,
                    site => site.SiteId,
                    (prev, site) => new { prev.appObject, prev.appObjectAttribute, prev.appObjectInstallation, prev.applicationSite, site }
                )
                .Join(
                    context.CurrentSites,
                    prev => prev.site.SiteId,
                    currentSite => currentSite.SiteId,
                    (prev, currentSite) => new { prev.appObject, prev.appObjectAttribute, prev.appObjectInstallation, prev.applicationSite, prev.site, currentSite }
                )
                .Join(
                    context.Applications,
                    prev => prev.applicationSite.ApplicationId,
                    application => application.ApplicationId,
                    (prev, application) => new { prev.appObject, prev.appObjectAttribute, prev.appObjectInstallation, prev.applicationSite, prev.site, prev.currentSite, application }
                )
                .Where(joined => 
                    joined.applicationSite.Status == 0 && 
                    joined.appObject.Status == 0
                )
                .Select(joined => new AppObjectAttribute
                {
                    AppObjAttrId = joined.appObjectAttribute.AppObjAttrId,
                    ObjectId = joined.appObjectAttribute.ObjectId,
                    Code = joined.appObjectAttribute.Code,
                    Value = joined.appObjectAttribute.Value,
                    AttrLongValue = joined.appObjectAttribute.AttrLongValue,
                    Status = joined.appObjectAttribute.Status,
                    Deleted = joined.appObjectAttribute.Deleted,
                    LastUpdated = joined.appObjectAttribute.LastUpdated,
                    UpdateSite = joined.appObjectAttribute.UpdateSite
                })
                .ToListAsync(cancellationToken);
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

}