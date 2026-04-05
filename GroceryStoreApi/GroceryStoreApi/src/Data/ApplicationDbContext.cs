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
    public DbSet<DailySale> DailySales { get; set; }
    public DbSet<DailyLoss> DailyLosses { get; set; }
    public DbSet<DailyReceipt> DailyReceipts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Inn).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Phone).HasMaxLength(20);

            entity.HasIndex(e => e.Inn).IsUnique();
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("groups");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StoreId);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Producer>(entity =>
        {
            entity.ToTable("producers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("grades");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.WeightG).HasColumnName("weight_g");
            entity.Property(e => e.VolumeMl).HasColumnName("volume_ml");

            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.ProducerId);
            entity.HasIndex(e => e.GradeId);

            entity.HasOne<Category>(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId);

            entity.HasOne<Producer>(e => e.Producer)
                .WithMany()
                .HasForeignKey(e => e.ProducerId);

            entity.HasOne<Grade>(e => e.Grade)
                .WithMany()
                .HasForeignKey(e => e.GradeId);
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("stock_items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Cost).IsRequired();
            entity.Property(e => e.Count).IsRequired();

            entity.HasIndex(e => e.StoreId);
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => new{e.StoreId, e.ProductId}).IsUnique();

            entity.HasOne<Product>(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.ProductId);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId);
            
            entity.HasOne<Group>(e => e.Group)
                .WithMany()
                .HasForeignKey(e => e.GroupId);
        });

        modelBuilder.Entity<DailySale>(entity =>
        {
            entity.ToTable("daily_sales");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.Income);

            entity.HasIndex(e => new { e.StoreId, e.Date });
        });

        modelBuilder.Entity<DailyLoss>(entity =>
        {
            entity.ToTable("daily_loss");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();

            entity.HasIndex(e => new { e.StoreId, e.Date });
        });

        modelBuilder.Entity<DailyReceipt>(entity =>
        {
            entity.ToTable("daily_receipts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).HasColumnType("date").IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.Cost);

            entity.HasIndex(e => new { e.StoreId, e.Date });
        });
    }
}