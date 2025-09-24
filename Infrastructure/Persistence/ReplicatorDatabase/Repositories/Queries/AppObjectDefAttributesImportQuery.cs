using Domain.Entities.Replicator;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Queries;

public class AppObjectDefAttributesImportQuery(ReplicatorDbContext context)
{
    public async Task<IEnumerable<AppObjectDefAttribute>> ExecuteAsync(CancellationToken cancellationToken)
    {
        return await context.AppObjects  // AppObject (FROM)
            
            // 1. Первый JOIN: AppObject -> AppObjectDef 
            .Join(context.AppObjectDefs,
                  appObject => appObject.ObjectId,        // ObjectId из AppObject
                  def => def.ObjectId,                     // ObjectId из AppObjectDef
                  (appObject, def) => new { appObject, def })
            
            // 2. Второй JOIN: -> AppObjectDefAttributes
            .Join(context.AppObjectDefAttributes,
                  joined => joined.def.AppObjDefId,       // AppObjDefId из AppObjectDef
                  attr => attr.AppObjDefId,               // AppObjDefId из AppObjectDefAttributes
                  (joined, attr) => new { joined.appObject, joined.def, attr })
            
            // 3. Третий JOIN: -> AppObjectDef (parent) - appObjectDef1
            .Join(context.AppObjectDefs,
                  joined => joined.def.ParentAppObjDefId, // ParentAppObjDefId из AppObjectDef
                  parentDef => parentDef.AppObjDefId,     // AppObjDefId из родительского AppObjectDef
                  (joined, parentDef) => new { joined.appObject, joined.def, joined.attr, parentDef })
            
            // 4. Четвертый JOIN: -> AppObjectInstallation
            .Join(context.AppObjectInstallations,
                  joined => joined.def.ObjectId,          // ObjectId из AppObjectDef
                  installation => installation.ObjectId,  // ObjectId из AppObjectInstallation
                  (joined, installation) => new { joined.appObject, joined.def, joined.attr, joined.parentDef, installation })
            
            // 5. Пятый JOIN: -> ApplicationSite
            .Join(context.ApplicationSites,
                  joined => joined.installation.AppSiteId, // AppSiteId из AppObjectInstallation
                  appSite => appSite.AppSiteId,            // AppSiteId из ApplicationSite
                  (joined, appSite) => new { joined.appObject, joined.def, joined.attr, joined.parentDef, joined.installation, appSite })
            
            // 6. Шестой JOIN: -> Site
            .Join(context.Sites,
                  joined => joined.appSite.SiteId,         // SiteId из ApplicationSite
                  site => site.SiteId,                     // SiteId из Site
                  (joined, site) => new { joined.appObject, joined.def, joined.attr, joined.parentDef, joined.installation, joined.appSite, site })
            
            // 7. Седьмой JOIN: -> CurrentSite
            .Join(context.CurrentSites,
                  joined => joined.site.SiteId,            // SiteId из Site
                  currentSite => currentSite.SiteId,       // SiteId из CurrentSite
                  (joined, currentSite) => new { joined.appObject, joined.def, joined.attr, joined.parentDef, joined.installation, joined.appSite, joined.site, currentSite })
            
            // 8. WHERE условия (фильтрация)
            .Where(result => 
                result.appSite.Status == 0 &&              // applicationSite.status = 0
                result.appObject.Status == 0 &&            // appObject.status = 0  
                result.def.Status == 0 &&                  // appObjectDef.status = 0
                (result.installation.Behaviour == 2 || result.installation.Behaviour == 3) &&
                result.def.Deftype == (int)DefTypes.Import) // appObjectDef.deftype = 2
            
            // 9. SELECT проекция (включая поля для группировки)
            .Select(result => new AppObjectDefAttribute
            {
                // Основные поля AppObjectDefAttribute
                AppObjDefAttrId = result.attr.AppObjDefAttrId,    // appobjdefattrid
                AppObjDefId = result.attr.AppObjDefId,            // appobjdefid
                Code = result.attr.Code,                          // attrcode
                Value = result.attr.Value,                        // attrvalue
                Attrlongvalue = result.attr.Attrlongvalue,        // attrlongvalue
                Status = result.attr.Status,                      // status
                Deleted = result.attr.Deleted,                    // deleted
                UpdateSite = result.attr.UpdateSite,              // updatesite
                
                // Дополнительные поля для группировки
                ObjectId = result.appObject.ObjectId,             // appObject.ObjectId
                ParentAppObjDefId = result.def.ParentAppObjDefId  // appObjectDef.parentappobjdefid
            })
            
            // 10. Асинхронное выполнение запроса
            .ToListAsync(cancellationToken);
    }
}

