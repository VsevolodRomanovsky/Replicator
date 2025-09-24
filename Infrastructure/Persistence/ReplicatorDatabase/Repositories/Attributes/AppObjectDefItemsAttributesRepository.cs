using Domain.Entities.Replicator;
using Domain.Models.Attributes;
using Microsoft.EntityFrameworkCore;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Rules.DTOs;
using Replicator.Rules.Mappers;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObjectDefItemAttributes;
using Replicator.Web.Console.DTOs.ObjectDetail;
using ReplicatorDatabase.Context;
using ReplicatorDatabase.Repositories.Queries;

namespace ReplicatorDatabase.Repositories.Attributes;

public class AppObjectDefItemsAttributesRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : 
    IAppObjectDefItemsAttributesRepository, IAppObjectDefItemsAttributesWebRepository
{
    public async Task<IEnumerable<AppObjectDefItemAttribute>> GetAppObjectDefItemAttributesAsync(int defType, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var exportQuery = new AppObjectDefItemAttributesQuery(context);
        return await exportQuery.ExecuteAsync(defType, cancellationToken);

    }

    public async Task<IEnumerable<AppObjectDefItemAttribute>> GetAppObjectDefItemAttributesByAppObjDefIdAsync(Guid appObjDefId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.AppObjectDefItemAttributes
            .Join(context.AppObjectDefItems,
                aodia => aodia.AppObjDefItemId,
                aodi => aodi.AppObjDefItemId,
                (aodia, aodi) => new { aodia, aodi }
            )
            .Where(x => x.aodi.AppObjDefId == appObjDefId && x.aodia.Code == "Column" && x.aodia.Status != 9 &&
                x.aodi.Status != 9 )
            .Select(x => new AppObjectDefItemAttribute
            {
                AppObjDefItemAttrId = x.aodia.AppObjDefItemAttrId,
                Value = x.aodia.Value
            })
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<AppObjectDefItemAttributesListDto>> GetAppObjectDefItemAttributesListByAppObjDefIdAsync(
        Guid appObjDefId,
        CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var result = await context.AppObjectDefItemAttributes
            .Join(context.AppObjectDefItems,
                attr => attr.AppObjDefItemId,
                item => item.AppObjDefItemId,
                (attr, item) => new { attr, item })
            .Where(x => x.item.AppObjDefId == appObjDefId
                        && (x.attr.Code == "Column" || x.attr.Code == "FieldAction") && x.attr.Status != 9 && x.item.Status != 9 )
            .GroupBy(x => x.attr.AppObjDefItemId)
            .Select(g => new AppObjectDefItemAttributesListDto
            {
                AppObjDefItemId = g.Key,
                Column = g.FirstOrDefault(x => x.attr.Code == "Column") != null
                    ? g.First(x => x.attr.Code == "Column").attr.Value
                    : null,
                FieldAction = g.FirstOrDefault(x => x.attr.Code == "FieldAction") != null
                    ? g.First(x => x.attr.Code == "FieldAction").attr.Value
                    : null
            })
            .ToListAsync(cancellationToken);

        return result;
    }
    public async Task<AppObjectDefItemAttributeDetailDto> GetAppObjectDefItemAttributeAsync(
        Guid appObjDefItemId,
        CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var attributeDtos = await context.AppObjectDefItemAttributes

            .Where(a => a.AppObjDefItemId == appObjDefItemId)
            .Select(a => new DefItemAttributeDto(a.ObjectId, a.Code, a.Value, a.AppObjDefItemId))
            .ToListAsync(cancellationToken);

        var mapper = new AppObjectDefItemAttributesMapper();
        var typedAttributes = mapper.Map(attributeDtos)
            .Attributes
            .FirstOrDefault(a => a.AppObjDefItemId == appObjDefItemId)
            ?? new AppObjectDefItemAttributesItem();

        return new AppObjectDefItemAttributeDetailDto
        {
            Column = typedAttributes.Column,
            Action = typedAttributes.FieldAction?.ToString(),
            Value = typedAttributes.GenericValue
        };
    }
}