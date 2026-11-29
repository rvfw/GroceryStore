using Microsoft.EntityFrameworkCore;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Store> Stores { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Producer> Producers { get; set; }
    public DbSet<Grade> Grades { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<StockItem> StockItems { get; set; }
    public DbSet<StockBatch> StockBatches { get; set; }
    public DbSet<DailySale> DailySales { get; set; }
    public DbSet<DailyLoss> DailyLosses { get; set; }
    public DbSet<DailyReceipt> DailyReceipts { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<StoreMember> StoreMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(320);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<StoreMember>(entity =>
        {
            entity.ToTable("store_members");
            entity.HasKey(e => new { e.StoreId, e.UserId });
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Store>().WithMany().HasForeignKey(e => e.StoreId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Inn).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.WarehouseVolumeMl);
            entity.HasOne<User>().WithMany().HasForeignKey(e => e.OwnerId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Inn).IsUnique();
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("groups");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.StoreId);
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.ToTable("producers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("grades");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.WeightG).HasColumnName("weight_g");
            entity.Property(e => e.VolumeMl).HasColumnName("volume_ml");
            entity.Property(e => e.ShelfLifeDays).HasColumnName("shelf_life_days");
            
            entity.ToTable("products", t =>
            {
                t.HasCheckConstraint("CK_Products_WeightG_Positive", "weight_g > 0");
                t.HasCheckConstraint("CK_Products_VolumeMl_Positive", "volume_ml >= 0");
                t.HasCheckConstraint("CK_Products_ShelfLifeDays_Positive", "shelf_life_days >= 0");
            });

            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.ProducerId);
            entity.HasIndex(e => e.GradeId);
            entity.HasIndex(e => e.Title)
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");

            entity.HasOne<Category>(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Producer>(e => e.Producer)
                .WithMany()
                .HasForeignKey(e => e.ProducerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Grade>(e => e.Grade)
                .WithMany()
                .HasForeignKey(e => e.GradeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("stock_items", t =>
            {
                t.HasCheckConstraint("CK_StockItems_Cost_Positive", "cost >= 0");
                t.HasCheckConstraint("CK_StockItems_Count_Positive", "count >= 0");
            });
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cost).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Count).IsRequired();

            entity.HasIndex(e => e.StoreId);
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => new { e.StoreId, e.ProductId, e.GroupId }).IsUnique();

            entity.HasOne<Product>(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId);

            entity.HasOne(e => e.Group)
                .WithMany()
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<StockBatch>(entity =>
        {
            entity.ToTable("stock_batches", t =>
            {
                t.HasCheckConstraint("CK_StockBatches_Quantity_Positive", "quantity >= 0");
                t.HasCheckConstraint("CK_StockBatches_UnitCost_Positive", "unit_cost >= 0");
            });

            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReceivedDate).HasColumnType("date").IsRequired();
            entity.Property(e => e.ExpiresOn).HasColumnType("date");
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18,2)").IsRequired();

            entity.HasIndex(e => e.StoreId);
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => e.GroupId);
            entity.HasIndex(e => e.ExpiresOn);
            entity.HasIndex(e => new { e.StoreId, e.ProductId, e.GroupId, e.ExpiresOn });

            entity.HasOne<Product>(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Group)
                .WithMany()
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<DailySale>(entity =>
        {
            entity.ToTable("daily_sales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.StoreId, e.Date });
            entity.HasIndex(e => new { e.ProductId, e.Date });
        });

        modelBuilder.Entity<DailyLoss>(entity =>
        {
            entity.ToTable("daily_loss");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.StoreId, e.Date });
        });

        modelBuilder.Entity<DailyReceipt>(entity =>
        {
            entity.ToTable("daily_receipts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.Cost).HasColumnType("decimal(18,2)").IsRequired();

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.StoreId, e.Date });
        });
    }
}
