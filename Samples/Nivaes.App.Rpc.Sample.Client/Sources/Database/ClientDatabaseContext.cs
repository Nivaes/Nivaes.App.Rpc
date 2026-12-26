using Microsoft.EntityFrameworkCore;
using Nivaes.App.Rpc.Client;
using Nivaes.App.Rpc.EntityFrameworkCore;

namespace Nivaes.App.Rpc.Sample.Client;

public class ClientDatabaseContext : DbContext
{
    #region Constructors
    //public DatabaseContext()
    // : base()
    //{
    //}

    public ClientDatabaseContext(DbContextOptions<ClientDatabaseContext> options)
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

        modelBuilder.Entity<UserDataModel>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(e => e.IdUser);

            entity.RpcProperties();

            entity.Property(up => up.IdUser)
              .IsRequired()
              .HasColumnName("IdUser");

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
            entity.HasKey(e => e.IdAddress);

            entity.RpcProperties();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CategoryDataModel>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(e => e.IdCategory);

            entity.RpcProperties();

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

    //public static string databasePath = "client.db";

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//    {
//        SQLitePCL.Batteries_V2.Init();

//        optionsBuilder.UseSqlite($"Data Source={databasePath}");
//            //.RpcIntegration();
//            //.UseModel(Client.Database.DatabaseContextModel.Instance);

//        base.OnConfiguring(optionsBuilder);
//    }
}