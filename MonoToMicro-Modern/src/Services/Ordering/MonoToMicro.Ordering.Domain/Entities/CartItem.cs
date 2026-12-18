namespace MonoToMicro.Ordering.Domain.Entities;

public class CartItem
{
    public int Id { get; set; }
    public string CartId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int Count { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}
