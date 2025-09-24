using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Replicator.Contracts.Services.Execution.EntityTypes;

namespace Replicator.Services.EntityTypes;

public class EntityTypeService: IEntityTypeService
{
    public Type? EntityType { get; set; }
    public IEntityType? EntityTypeMetadata { get; set; }
    public string? DateField { get; set; }
    public IEnumerable<string> PrimaryKeyFields { get; set; } = [];

    public string? Schema { get; set; }
    public void Init(DbContext dbContext, string tableSource)
    {
        EntityType = GetEntityType(dbContext, tableSource);
        EntityTypeMetadata = GetEntityTypeMetadata(dbContext, EntityType);
        Schema = EntityTypeMetadata.GetSchema();
        DateField = FindDateField(EntityType);
        
        var primaryKey = EntityTypeMetadata.FindPrimaryKey();
        if (primaryKey != null)
        {
            PrimaryKeyFields = primaryKey.Properties.Select(p => p.Name);
        }
    }
    
    private static Type GetEntityType(DbContext dbContext, string tableSource)
    {
        var dbSetProperty = dbContext.GetType().GetProperty(tableSource, BindingFlags.Public | BindingFlags.Instance);
        if (dbSetProperty == null)
        {
            throw new InvalidOperationException($"Could not find DbSet property '{tableSource}' on the context.");
        }
        var dbSetType = dbSetProperty.PropertyType;
        return dbSetType.GetGenericArguments()[0];
    }

    private static IEntityType GetEntityTypeMetadata(DbContext dbContext, Type entityType)
    {
        var model = dbContext.Model;
        var entityTypeMetadata = model.FindEntityType(entityType);
        if (entityTypeMetadata == null)
        {
            throw new InvalidOperationException("Entity type metadata not found for entity type.");
        }
        return entityTypeMetadata;
    }
    
    private static string? FindDateField(IReflect entityType)
    {
        // Возможные названия поля
        var possibleDateFields = new[] { "LastUpdatedUTC", "LastupdatedUTC" };

        // Получить все свойства сущности
        var properties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Искать свойство, которое соответствует типу DateTime и одному из возможных названий поля
        return (possibleDateFields
            .Select(field => properties.FirstOrDefault(p =>
                p.Name.Equals(field, StringComparison.OrdinalIgnoreCase) &&
                (p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(DateTime?))))
            .Where(property => property != null)
            .Select(property => property?.Name)).FirstOrDefault();
    }
}