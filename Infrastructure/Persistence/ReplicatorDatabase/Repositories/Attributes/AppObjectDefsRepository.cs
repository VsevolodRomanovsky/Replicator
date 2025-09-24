using Domain.Entities.Replicator;
using Domain.Models.Attributes;
using Microsoft.EntityFrameworkCore;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Rules.Mappers;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObjectDef;
using Replicator.Web.Console.DTOs.ObjectDetail;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Attributes;

public class AppObjectDefsRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : IAppObjectDefsRepository, IAppObjectDefsWebRepository
{
    public async Task<IEnumerable<AppObjectDef>> GetAppObjectsDefByObjectIdAsync(Guid objectId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.AppObjectDefs.AsQueryable();

        query = query.Where(t => t.ObjectId == objectId && t.Status != 9);

        return await query.ToListAsync(cancellationToken);
    }
    public async Task<AppObjectDefDetailDto?> GetAppObjectDefDetailAsync(Guid appobjdefid, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var appDef = await context.AppObjectDefs
            .FirstOrDefaultAsync(o => o.AppObjDefId == appobjdefid, cancellationToken);

        if (appDef == null)
            return null;

        var attributeDtos = await context.AppObjectDefAttributes
            .Where(a => a.AppObjDefId == appobjdefid)
            .Select(a => new DefAttributeDto(a.AppObjDefId, a.Code, a.Value))
            .ToListAsync(cancellationToken);

        var mapper = new AppObjectDefAttributesMapper();
        var typedAttributes = mapper.Map(attributeDtos)
            .Attributes
            .FirstOrDefault(a => a.ObjectId == appobjdefid)
            ?? new AppObjectDefAttributesItem();

        return new AppObjectDefDetailDto
        {
            AppObjDefId = appDef.AppObjDefId,
            Guid = appDef.Guid,
            Name = appDef.Name,
            Status = appDef.Status,
            ParentAppObjDefId = appDef.ParentAppObjDefId,
            Deftype = appDef.Deftype,

            SelFieldMethod = typedAttributes.SelFieldMethod.ToString(),
            Order = typedAttributes.Order.ToString(),
            GenericFilter = typedAttributes.GenericFilter,
            TableSourceOrTarget = appDef.Deftype == 1
                ? typedAttributes.TableSource
                : typedAttributes.TableTarget
        };
    }

    public async Task CreateAppObjectDefAsync(AppObjectDef appObjectDef, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.AppObjectDefs.Add(appObjectDef);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAppObjectDefAsync(Guid appObjectDefId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.AppObjectDefs
            .FirstOrDefaultAsync(x => x.AppObjDefId == appObjectDefId, cancellationToken);

        if (entity is null)
            return; 

        entity.Status = 9;          
        entity.Deleted = DateTime.Now;

        await context.SaveChangesAsync(cancellationToken);
    }
}