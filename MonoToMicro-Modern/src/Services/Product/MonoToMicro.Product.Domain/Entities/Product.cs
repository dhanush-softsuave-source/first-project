using MonoToMicro.Product.Domain.Enums;

namespace MonoToMicro.Product.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string SkuNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal SalePrice { get; set; }
    public int Inventory { get; set; }
    public string ImageBlobName { get; set; } = string.Empty;
    public ProductStatus Status { get; set; } = ProductStatus.Active;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public void UpdateDetails(string title, string description, decimal price, decimal salePrice, int inventory, int categoryId)
    {
        Title = title;
        Description = description;
        Price = price;
        SalePrice = salePrice;
        Inventory = Math.Max(0, inventory);
        CategoryId = categoryId;
        Status = Inventory == 0 ? ProductStatus.OutOfStock : ProductStatus.Active;
    }

    public void DeductStock(int quantity)
    {
        Inventory = Math.Max(0, Inventory - quantity);
        if (Inventory == 0)
        {
            Status = ProductStatus.OutOfStock;
        }
    }
}
