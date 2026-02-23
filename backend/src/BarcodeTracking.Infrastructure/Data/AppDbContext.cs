using BarcodeTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarcodeTracking.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(b =>
        {
            b.ToTable("products");
            b.HasKey(p => p.Id);
            b.Property(p => p.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(p => p.ProductCode).HasColumnName("product_code").HasMaxLength(19).IsRequired();
            b.HasIndex(p => p.ProductCode).IsUnique();
            b.Property(p => p.CreatedAt).HasColumnName("created_at");
        });
    }
}
