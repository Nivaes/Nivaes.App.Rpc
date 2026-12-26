using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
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

            var primaryKey = entityType.FindPrimaryKey()
                ?? throw new InvalidOperationException($"The entity {entity.GetType().FullName} doesn't have a primary key.");

            var keyValues = primaryKey.Properties
               .Select(property => property.PropertyInfo?.GetValue(entity)
                   ?? property.FieldInfo?.GetValue(entity)
                   ?? throw new InvalidOperationException($"The key property {property.Name} cannot be read."))
               .ToArray();

            var existing = await db.FindAsync(
                entityType.ClrType,
                keyValues);

            if (existing == null)
            {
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
}
