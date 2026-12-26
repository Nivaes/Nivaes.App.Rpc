using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Nivaes.App.Rpc.EntityFrameworkCore
{
    public static class RpcEntityFrameworkCoreExtension
    {
        public static EntityTypeBuilder<TEntry> RpcProperties<TEntry>(this EntityTypeBuilder<TEntry> entity)
            where TEntry : class, IRpcDataModel
        {
            //entity.HasIndex(up => up.IdTenant)
            //    .IsUnique(false);

            //entity.Property(up => up.IdTenant)
            //    .IsRequired()
            //    .HasColumnName("IdTenant");

            entity.HasIndex(up => up.DateTimeStampTicks)
             .IsUnique(false);

            entity.Property(up => up.DateTimeStampTicks)
                .IsRequired()
                .HasColumnName("DateTimeStampTicks");

            entity.HasIndex(up => up.DeleteDateTimeStampTicks)
               .IsUnique(false);

            entity.Property(up => up.DeleteDateTimeStampTicks)
                .IsRequired(false)
                .HasColumnName("DeleteDateTimeStampTicks");

            return entity;
        }
    }
}
