using Domain.Entities.Replicator;
using Domain.Models.Attributes;
using Microsoft.EntityFrameworkCore;
using Replicator.Rules.Abstractions.Infrastructure;
using Replicator.Rules.Mappers;
using Replicator.Web.Console.Abstractions.Infrastructure;
using Replicator.Web.Console.DTOs.AppObject;
using Replicator.Web.Console.DTOs.ObjectDetail;
using ReplicatorDatabase.Context;

namespace ReplicatorDatabase.Repositories.Attributes;

public class AppObjectRepository(IDbContextFactory<ReplicatorDbContext> dbContextFactory) : IAppObjectRepository, IAppObjectWebRepository
{
    public async Task<IEnumerable<AppObject>> GetAppObjectsByApplicationIdAsync(Guid applicationId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var query = context.AppObjects.AsQueryable();

        query = query.Where(t => t.ApplicationId == applicationId && t.Status != 9 );

        return await query.ToListAsync(cancellationToken);
    }
    public async Task<AppObjectDetailDto?> GetAppObjectDetailAsync(Guid objectId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var appObject = await context.AppObjects
            .FirstOrDefaultAsync(o => o.ObjectId == objectId, cancellationToken);

        if (appObject == null)
            return null;

        var attributeDtos = await context.AppObjectAttributes
            .Where(a => a.ObjectId == objectId)
            .Select(a => new AttributeDto(a.ObjectId, a.Code, a.Value))
            .ToListAsync(cancellationToken);

        var mapper = new AppObjectAttributesMapper();
        var typedAttributes = mapper.Map(attributeDtos)
            .Attributes
            .FirstOrDefault(a => a.ObjectId == objectId)
            ?? new AppObjectAttributesItem();

        return new AppObjectDetailDto
        {
            ObjectId = appObject.ObjectId,
            Guid = appObject.Guid,
            Name = appObject.Name,
            Description = appObject.Description,
            Status = appObject.Status,
            Objstatus = appObject.Objstatus,
            Version = appObject.Version,

            EncodeDept = typedAttributes.EncodeDept.ToString(),
            TimeFilter = typedAttributes.TimeFilter.ToString(),
            InstFilter = typedAttributes.InstFilter.ToString()
        };
    }

    public async Task CreateAppObjectAsync(AppObject appObject, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        context.AppObjects.Add(appObject);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAppObjectAsync(Guid objectId, CancellationToken cancellationToken)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.AppObjects
            .FirstOrDefaultAsync(x => x.ObjectId == objectId, cancellationToken);

        if (entity is null)
            return;

        entity.Status = 9;
        entity.Deleted = DateTime.Now;

        await context.SaveChangesAsync(cancellationToken);
    }
}