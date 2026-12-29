using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.EntityFrameworkCore;

namespace Nivaes.App.Rpc.Sample.Server;

public class ServerDatabaseContext : DbContext
{
    #region Constructors
    public ServerDatabaseContext()
     : base()
    {
    }

    public ServerDatabaseContext(DbContextOptions<ServerDatabaseContext> options)
        : base(options)
    {
    }
    #endregion

    #region DbSet
    public DbSet<UserDataModel> Users { get; set; }
    public DbSet<ProductDataModel> Products { get; set; }
    public DbSet<OrderDataModel> Orders { get; set; }
    public DbSet<AddressDataModel> Addresses { get; set; }
    public DbSet<CategoryDataModel> Categories { get; set; }
    public DbSet<InventoryDataModel> Inventories { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("Relationals");

        modelBuilder.Entity<UserDataModel>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(e => e.IdUser);

            entity.Property(up => up.IdUser)
              .IsRequired()
              .HasColumnName("IdUser");

            entity.RpcProperties();

            entity.Property(e => e.Identification)
                .IsRequired()
                .HasColumnName("Identification");

            entity.Ignore(i => i.ProfileAvatar);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasColumnName("Name");

            entity.HasIndex(e => e.Name);

            entity.Property(e => e.GivenName)
                .IsRequired()
                .HasColumnName("GivenName");

            entity.HasIndex(e => e.GivenName);

            entity.Property(e => e.FamilyName)
                .IsRequired()
                .HasColumnName("FamilyName");

            entity.HasIndex(e => e.FamilyName);

            entity.Property(e => e.Email)
                .HasColumnName("Email");

            entity.Property(e => e.PhoneNumber)
                .HasColumnName("PhoneNumber");

            
        });

        modelBuilder.Entity<ProductDataModel>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(e => e.IdProduct);

            entity.RpcProperties();

            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.IdCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderDataModel>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(e => e.IdOrder);

            entity.RpcProperties();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Address)
                .WithMany()
                .HasForeignKey(e => e.IdAddress)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AddressDataModel>(entity =>
        {
            entity.ToTable("Addresses");

            entity.RpcProperties();

            entity.HasKey(e => e.IdAddress);
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CategoryDataModel>(entity =>
        {
            entity.ToTable("Categories");

            entity.RpcProperties();

            entity.HasKey(e => e.IdCategory);
            entity.HasOne(e => e.ParentCategory)
                .WithMany()
                .HasForeignKey(e => e.IdParentCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryDataModel>(entity =>
        {
            entity.ToTable("Inventories");
            entity.HasKey(e => e.IdInventory);

            entity.RpcProperties();

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}