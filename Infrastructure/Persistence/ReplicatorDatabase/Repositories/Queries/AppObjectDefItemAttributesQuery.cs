using Domain.Entities.Replicator;
using Microsoft.EntityFrameworkCore;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Queries;

public class AppObjectDefItemAttributesQuery(ReplicatorDbContext context)
{
    public async Task<IEnumerable<AppObjectDefItemAttribute>> ExecuteAsync(int defType, CancellationToken cancellationToken)
    {

        return await context.AppObjectDefs // FROM "Replicator"."AppObjectDef" AS a
            .Join( // INNER JOIN "Replicator"."AppObjectInstallation" AS a1
                context.AppObjectInstallations,
                a => a.ObjectId,
                a1 => a1.ObjectId,
                (a, a1) => new { a, a1 }
            )
            .Join( // INNER JOIN "Replicator"."ApplicationSite" AS a2
                context.ApplicationSites,
                prev => prev.a1.AppSiteId,
                a2 => a2.AppSiteId,
                (prev, a2) => new { prev.a, prev.a1, a2 }
            )
            .Join( // INNER JOIN "Replicator"."AppObject" AS a3
                context.AppObjects,
                prev => prev.a1.ObjectId,
                a3 => a3.ObjectId,
                (prev, a3) => new { prev.a, prev.a1, prev.a2, a3 }
            )
            .Join( // INNER JOIN "Replicator"."Site" AS s
                context.Sites,
                prev => prev.a2.SiteId,
                s => s.SiteId,
                (prev, s) => new { prev.a, prev.a1, prev.a2, prev.a3, s }
            )
            .Join( // INNER JOIN "Replicator"."CurrentSite" AS c
                context.CurrentSites,
                prev => prev.s.SiteId,
                c => c.SiteId,
                (prev, c) => new { prev.a, prev.a1, prev.a2, prev.a3, prev.s, c }
            )
            .Join( // INNER JOIN "Replicator"."AppObjectDefItem" AS appObjectDefItem
                context.AppObjectDefItems,
                prev => prev.a.AppObjDefId,
                appObjectDefItem => appObjectDefItem.AppObjDefId,
                (prev, appObjectDefItem) => new { prev.a, prev.a1, prev.a2, prev.a3, prev.s, prev.c, appObjectDefItem }
            )
            .Join( // INNER JOIN "Replicator"."AppObjectDefItemAttributes" AS appObjectDefItemAttributes
                context.AppObjectDefItemAttributes,
                prev => prev.appObjectDefItem.AppObjDefItemId,
                appObjectDefItemAttributes => appObjectDefItemAttributes.AppObjDefItemId,
                (prev, appObjectDefItemAttributes) => new { prev.a, prev.a1, prev.a2, prev.a3, prev.s, prev.c, prev.appObjectDefItem, appObjectDefItemAttributes }
            )
            .Where(result => 
                result.a.Deftype == defType &&
                result.a2.Status == 0 &&
                result.appObjectDefItemAttributes.Status == 0 &&
                result.a3.Status == 0 &&
                result.a.Status == 0
            )
            .Select(result => new AppObjectDefItemAttribute // SELECT ...
            {
                AppObjDefItemAttrId = result.appObjectDefItemAttributes.AppObjDefItemAttrId, // appObjectDefItemAttributes.appobjdefitemattrid
                AppObjDefId = result.a.AppObjDefId,                                           // a.appobjdefid
                ObjectId = result.a3.ObjectId,                                               // a3.objectid
                Description = result.appObjectDefItem.Description,                           // appObjectDefItem.description
                Code = result.appObjectDefItemAttributes.Code,                       // appObjectDefItemAttributes.attrcode
                Value = result.appObjectDefItemAttributes.Value,                     // appObjectDefItemAttributes.attrvalue
                
                // --- Заполняем остальные поля из основной сущности ---
                AppObjDefItemId = result.appObjectDefItemAttributes.AppObjDefItemId,
                AttrLongValue = result.appObjectDefItemAttributes.AttrLongValue,
                Status = result.appObjectDefItemAttributes.Status,
            })
            .ToListAsync(cancellationToken);
    }
}