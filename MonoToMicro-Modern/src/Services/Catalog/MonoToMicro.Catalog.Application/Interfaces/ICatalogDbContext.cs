using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Domain.Entities;

namespace MonoToMicro.Catalog.Application.Interfaces;

public interface ICatalogDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Category> Categories { get; }
    DbSet<ProcessedEvent> ProcessedEvents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
