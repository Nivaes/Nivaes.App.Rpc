using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;

namespace Nivaes.App.Rpc.EntityFrameworkCore;

internal static class DataContextExtension
{
    public static async Task UpdateItemAsync(this DbContext db, object entity, ILogger logger)
    {
        try
        {
            var entityType = db.Model.FindEntityType(entity.GetType())
                    ?? throw new InvalidOperationException($"The entity {entity.GetType().FullName} is not mapped.");

            var keyValues = GetPrimaryKeyValues(entityType, entity);

            var existing = await db.FindAsync(
                entityType.ClrType,
                keyValues);

            if (existing == null)
            {
                await ResolveExistingRelatedEntitiesAsync(
                    db,
                    entityType,
                    entity,
                    new HashSet<object>(ReferenceEqualityComparer.Instance));
                db.Add(entity);
            }
            else
            {
                db.Entry(existing).CurrentValues.SetValues(entity);
            }
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "An error occurred while updating the entity.");
        }
    }

    private static async Task ResolveExistingRelatedEntitiesAsync(
        DbContext db,
        IEntityType entityType,
        object entity,
        HashSet<object> visited)
    {
        if (!visited.Add(entity))
            return;

        foreach (var navigation in entityType.GetNavigations())
        {
            var relatedEntity = navigation.PropertyInfo?.GetValue(entity)
                ?? navigation.FieldInfo?.GetValue(entity);

            if (relatedEntity == null)
                continue;

            if (navigation.IsCollection)
            {
                var collectionAccessor = navigation.GetCollectionAccessor()
                    ?? throw new InvalidOperationException($"The navigation {navigation.Name} doesn't have a collection accessor.");

                foreach (var item in ((IEnumerable<object>)relatedEntity).ToArray())
                {
                    var existingRelatedEntity = await FindExistingRelatedEntityAsync(db, navigation.TargetEntityType, item);
                    if (existingRelatedEntity != null)
                    {
                        collectionAccessor.Remove(entity, item);
                        collectionAccessor.Add(entity, existingRelatedEntity, forMaterialization: false);
                    }
                    else
                    {
                        await ResolveExistingRelatedEntitiesAsync(db, navigation.TargetEntityType, item, visited);
                    }
                }
            }
            else
            {
                var existingRelatedEntity = await FindExistingRelatedEntityAsync(db, navigation.TargetEntityType, relatedEntity);
                if (existingRelatedEntity != null)
                {
                    if (navigation.PropertyInfo?.SetMethod != null)
                        navigation.PropertyInfo.SetValue(entity, existingRelatedEntity);
                    else if (navigation.FieldInfo != null)
                        navigation.FieldInfo.SetValue(entity, existingRelatedEntity);
                    else
                        throw new InvalidOperationException($"The navigation {navigation.Name} cannot be updated.");
                }
                else
                {
                    await ResolveExistingRelatedEntitiesAsync(db, navigation.TargetEntityType, relatedEntity, visited);
                }
            }
        }
    }

    private static async Task<object?> FindExistingRelatedEntityAsync(DbContext db, IEntityType entityType, object entity)
    {
        var keyValues = GetPrimaryKeyValues(entityType, entity);
        return await db.FindAsync(entityType.ClrType, keyValues);
    }

    private static object[] GetPrimaryKeyValues(IEntityType entityType, object entity)
    {
        var primaryKey = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException($"The entity {entity.GetType().FullName} doesn't have a primary key.");

        return primaryKey.Properties
            .Select(property => property.PropertyInfo?.GetValue(entity)
                ?? property.FieldInfo?.GetValue(entity)
                ?? throw new InvalidOperationException($"The key property {property.Name} cannot be read."))
            .ToArray();
    }
}
