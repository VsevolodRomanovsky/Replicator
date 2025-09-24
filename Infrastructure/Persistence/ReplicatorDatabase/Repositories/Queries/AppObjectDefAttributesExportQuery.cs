using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Queries;

public class AppObjectDefAttributesExportQuery(ReplicatorDbContext context)
{
    public async Task<IEnumerable<AppObjectDefAttribute>> ExecuteAsync(CancellationToken cancellationToken)
    {
        return await context.AppObjectDefs
        .Join(
            context.AppObjectDefAttributes,
            appObjectDef => appObjectDef.AppObjDefId,
            appObjectDefAttributes => appObjectDefAttributes.AppObjDefId,
            (appObjectDef, appObjectDefAttributes) => new { appObjectDef, appObjectDefAttributes }
        )
        .Join(
            context.AppObjectInstallations,
            prev => prev.appObjectDef.ObjectId,
            appObjectInstallation => appObjectInstallation.ObjectId,
            (prev, appObjectInstallation) => new { prev.appObjectDef, prev.appObjectDefAttributes, appObjectInstallation }
        )
        .Join(
            context.ApplicationSites,
            prev => prev.appObjectInstallation.AppSiteId,
            applicationSite => applicationSite.AppSiteId,
            (prev, applicationSite) => new { prev.appObjectDef, prev.appObjectDefAttributes, prev.appObjectInstallation, applicationSite }
        )
        .Join(
            context.AppObjects,
            prev => prev.appObjectInstallation.ObjectId,
            appObject => appObject.ObjectId,
            (prev, appObject) => new { prev.appObjectDef, prev.appObjectDefAttributes, prev.appObjectInstallation, prev.applicationSite, appObject }
        )
        .Join(
            context.Sites,
            prev => prev.applicationSite.SiteId,
            site => site.SiteId,
            (prev, site) => new { prev.appObjectDef, prev.appObjectDefAttributes, prev.appObjectInstallation, prev.applicationSite, prev.appObject, site }
        )
        .Join(
            context.CurrentSites,
            prev => prev.site.SiteId,
            currentSite => currentSite.SiteId,
            (prev, currentSite) => new { prev.appObjectDef, prev.appObjectDefAttributes, prev.appObjectInstallation, prev.applicationSite, prev.appObject, prev.site, currentSite }
        )
        .Where(result =>
            result.appObjectDef.Deftype == 1 &&
            (result.appObjectInstallation.Behaviour == 1 || result.appObjectInstallation.Behaviour == 3) &&
            result.applicationSite.Status == 0 &&
            result.appObject.Status == 0 &&
            result.appObjectDef.Status == 0
        )
        .Select(result => new AppObjectDefAttribute
        {
            AppObjDefAttrId = result.appObjectDefAttributes.AppObjDefAttrId,
            AppObjDefId = result.appObjectDefAttributes.AppObjDefId,
            Code = result.appObjectDefAttributes.Code,
            Value = result.appObjectDefAttributes.Value,
            Attrlongvalue = result.appObjectDefAttributes.Attrlongvalue,
            Status = result.appObjectDefAttributes.Status,
            Deleted = result.appObjectDefAttributes.Deleted,
            UpdateSite = result.appObjectDefAttributes.UpdateSite,
            ObjectId = result.appObject.ObjectId
        }).ToListAsync(cancellationToken);
    }
}