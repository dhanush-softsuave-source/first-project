using Microsoft.EntityFrameworkCore;
using MonoToMicro.Product.Domain.Entities;
using MonoToMicro.Product.Infrastructure.Persistence.Configurations;
using ProductEntity = MonoToMicro.Product.Domain.Entities.Product;

namespace MonoToMicro.Product.Infrastructure.Persistence;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();
    public DbSet<ProductSpec> ProductSpecs => Set<ProductSpec>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new ProcessedEventConfiguration());
        modelBuilder.ApplyConfiguration(new ProductSpecConfiguration());
    }
}
