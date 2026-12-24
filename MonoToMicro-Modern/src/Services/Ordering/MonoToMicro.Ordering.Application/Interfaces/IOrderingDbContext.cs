using Microsoft.EntityFrameworkCore;
using MonoToMicro.Ordering.Domain.Entities;

namespace MonoToMicro.Ordering.Application.Interfaces;

public interface IOrderingDbContext
{
    DbSet<Order> Orders { get; }
    DbSet<OrderDetail> OrderDetails { get; }
    DbSet<CartItem> CartItems { get; }
    DbSet<CartDocumentEntity> CartDocuments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
