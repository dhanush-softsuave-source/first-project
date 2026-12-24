using Microsoft.EntityFrameworkCore;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Domain.Entities;
using MonoToMicro.Ordering.Infrastructure.Persistence.Configurations;

namespace MonoToMicro.Ordering.Infrastructure.Persistence;

public class OrderingDbContext : DbContext, IOrderingDbContext
{
    public OrderingDbContext(DbContextOptions<OrderingDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<CartDocumentEntity> CartDocuments => Set<CartDocumentEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new CartDocumentConfiguration());
    }
}
