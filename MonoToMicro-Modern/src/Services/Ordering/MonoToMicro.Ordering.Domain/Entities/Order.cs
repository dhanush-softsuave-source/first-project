using MonoToMicro.Ordering.Domain.Enums;

namespace MonoToMicro.Ordering.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Username { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Submitted;

    public List<OrderDetail> OrderDetails { get; set; } = new();
}

public class OrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string SkuNumber { get; set; } = string.Empty;
    public string ProductTitle { get; set; } = string.Empty;
    public string? ImageBlobName { get; set; }
    public int Count { get; set; }
    public decimal UnitPrice { get; set; }

    public Order? Order { get; set; }
}
