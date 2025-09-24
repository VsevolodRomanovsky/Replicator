using Domain.Models.Attributes;
using Microsoft.EntityFrameworkCore;
using Replicator.Contracts.Repositories.Replicator;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories
{
    public class PackageMetadataRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory)
        : IPackageMetadataRepository
    {
        public async Task<IEnumerable<PackageMetadataAttributesItem>> GetPackageMetadataAsync(CancellationToken cancellationToken)
        {
            await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var query = context.AppObjectDefAttributes
                .Join(
                    context.AppObjectDefs,
                    a => a.AppObjDefId,
                    a0 => a0.AppObjDefId,
                    (a, a0) => new { a, a0 }
                )
                .Join(
                    context.AppObjectInstallations,
                    prev => prev.a0.ObjectId,
                    a1 => a1.ObjectId,
                    (prev, a1) => new { prev.a, prev.a0, a1 }
                )
                .Join(
                    context.ApplicationSites,
                    prev => prev.a1.AppSiteId,
                    a2 => a2.AppSiteId,
                    (prev, a2) => new { prev.a, prev.a0, prev.a1, a2 }
                )
                .Join(
                    context.AppObjects,
                    prev => prev.a1.ObjectId,
                    a3 => a3.ObjectId,
                    (prev, a3) => new { prev.a, prev.a0, prev.a1, prev.a2, a3 }
                )
                .GroupJoin(
                    context.LastExportRunDates,
                    prev => prev.a0.AppObjDefId,
                    l => l.AppObjDefId,
                    (prev, lGroup) => new { prev.a, prev.a0, prev.a1, prev.a2, prev.a3, lGroup }
                )
                .SelectMany(
                    prev => prev.lGroup
                        .OrderByDescending(l => l.RunDate)
                        .Take(1)
                        .DefaultIfEmpty(),
                    (prev, t) => new { prev.a, prev.a0, prev.a1, prev.a2, prev.a3, t }
                )
                .Join(
                    context.Sites,
                    prev => prev.a2.SiteId,
                    s => s.SiteId,
                    (prev, s) => new { prev.a, prev.a0, prev.a1, prev.a2, prev.a3, prev.t, s }
                )
                .Join(
                    context.CurrentSites,
                    prev => prev.s.SiteId,
                    c => c.SiteId,
                    (prev, c) => new { prev.a, prev.a0, prev.a1, prev.a2, prev.a3, prev.t, prev.s, c }
                )
                .Join(
                    context.Applications,
                    prev => prev.a2.ApplicationId,
                    a4 => a4.ApplicationId,
                    (prev, a4) => new { prev.a, prev.a0, prev.a1, prev.a2, prev.a3, prev.t, prev.s, prev.c, a4 }
                )
                .Where(joined =>
                    joined.a0.Deftype == 1m &&
                    joined.a2.Status == 0m &&
                    joined.a3.Status == 0m
                )
                .Select(joined => new PackageMetadataAttributesItem
                {
                    LastExportRunDateId = joined.t != null ? joined.t.LastExpRunDateId : null,
                    AppCode = joined.a4.Guid,
                    AppObjectGuid = joined.a3.Guid,
                    AppObjectDefGuid = joined.a0.Guid,
                    DefType = joined.a0.Deftype,
                    AppSiteId = joined.a2.AppSiteId,
                    RunDate = joined.t != null ? joined.t.RunDate : DateTime.MinValue,
                    AppObjDefId = joined.a0.AppObjDefId,
                    AppSiteCode = joined.a2.Appsitecode,
                    DestinationSite = joined.t != null ? joined.t.DestinationSite : null,
                    ObjectId = joined.a3.ObjectId
                })
                .Distinct().OrderBy(t=>t.AppObjectGuid);

            var result = await query.ToListAsync(cancellationToken);

            if (result == null)
            {
                throw new InvalidOperationException("No package metadata found matching the criteria.");
            }

            return result;
        }
    }
}