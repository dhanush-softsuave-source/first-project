using MonoToMicro.Catalog.Domain.Enums;

namespace MonoToMicro.Catalog.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string SkuNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal SalePrice { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Inventory { get; set; }
    public string? ImageBlobName { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public void DeductStock(int quantity)
    {
        Inventory = Math.Max(0, Inventory - quantity);
        if (Inventory == 0)
        {
            Status = ProductStatus.OutOfStock;
        }
    }
}
