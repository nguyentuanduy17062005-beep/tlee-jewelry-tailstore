using Microsoft.EntityFrameworkCore;
using Tailstore.API.Models;

namespace Tailstore.API.Data;

/// <summary>
/// EF Core DbContext cho Tailstore – PostgreSQL via Npgsql.
/// </summary>
public class TailstoreDbContext : DbContext
{
    public TailstoreDbContext(DbContextOptions<TailstoreDbContext> options) : base(options) { }

    // ───────── DbSets ─────────
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ═══════════════════════════════════════════════════
        // USER
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Phone).HasMaxLength(20);

            // Unique index on Email
            entity.HasIndex(u => u.Email)
                  .IsUnique()
                  .HasDatabaseName("IX_Users_Email");
        });

        // ═══════════════════════════════════════════════════
        // CATEGORY
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Slug).IsRequired().HasMaxLength(200);

            // Unique index on Slug
            entity.HasIndex(c => c.Slug)
                  .IsUnique()
                  .HasDatabaseName("IX_Categories_Slug");
        });

        // ═══════════════════════════════════════════════════
        // PRODUCT
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(300);
            entity.Property(p => p.Slug).IsRequired().HasMaxLength(300);

            // Unique index on Slug
            entity.HasIndex(p => p.Slug)
                  .IsUnique()
                  .HasDatabaseName("IX_Products_Slug");

            // Precision(18,2) cho các cột tiền tệ
            entity.Property(p => p.Price).HasPrecision(18, 2);
            entity.Property(p => p.CompareAtPrice).HasPrecision(18, 2);

            // FK → Category: Restrict (không xóa danh mục khi còn sản phẩm)
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ═══════════════════════════════════════════════════
        // ADDRESS
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.FullName).IsRequired().HasMaxLength(200);
            entity.Property(a => a.Phone).IsRequired().HasMaxLength(20);
            entity.Property(a => a.Street).IsRequired().HasMaxLength(500);
            entity.Property(a => a.Ward).IsRequired().HasMaxLength(200);
            entity.Property(a => a.District).IsRequired().HasMaxLength(200);
            entity.Property(a => a.City).IsRequired().HasMaxLength(200);

            // FK → User: Cascade (xóa user thì xóa địa chỉ)
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Addresses)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══════════════════════════════════════════════════
        // CART ITEM
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.Id);

            // FK → User: Cascade
            entity.HasOne(ci => ci.User)
                  .WithMany(u => u.CartItems)
                  .HasForeignKey(ci => ci.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // FK → Product: Cascade (xóa sản phẩm → xóa cart item liên quan)
            entity.HasOne(ci => ci.Product)
                  .WithMany(p => p.CartItems)
                  .HasForeignKey(ci => ci.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══════════════════════════════════════════════════
        // ORDER
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);

            // FK → User: Restrict (giữ lịch sử đơn hàng dù user bị vô hiệu hoá)
            entity.HasOne(o => o.User)
                  .WithMany(u => u.Orders)
                  .HasForeignKey(o => o.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // FK → Address: SetNull (vẫn giữ đơn hàng dù địa chỉ bị xóa)
            entity.HasOne(o => o.ShippingAddress)
                  .WithMany(a => a.Orders)
                  .HasForeignKey(o => o.ShippingAddressId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══════════════════════════════════════════════════
        // ORDER DETAIL
        // ═══════════════════════════════════════════════════
        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(od => od.Id);
            entity.Property(od => od.UnitPrice).HasPrecision(18, 2);

            // FK → Order: Cascade (xóa đơn hàng → xóa toàn bộ dòng chi tiết)
            entity.HasOne(od => od.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(od => od.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            // FK → Product: Restrict (giữ lịch sử dù sản phẩm bị ẩn/xóa)
            entity.HasOne(od => od.Product)
                  .WithMany(p => p.OrderDetails)
                  .HasForeignKey(od => od.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
