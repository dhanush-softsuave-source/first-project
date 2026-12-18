using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Catalog.Domain.Entities;
using MonoToMicro.Catalog.Domain.Exceptions;

namespace MonoToMicro.Catalog.Application.Features.Products.Queries;

public class GetProductByIdHandler
{
    private readonly ICatalogDbContext _db;

    public GetProductByIdHandler(ICatalogDbContext db)
    {
        _db = db;
    }

    public async Task<Product> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product ?? throw new ProductNotFoundException(id);
    }
}
