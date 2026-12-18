namespace MonoToMicro.Contracts.Events;

public record OrderPlacedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
    public int OrderId { get; init; }
    public string CustomerUsername { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();
}

public record OrderItemDto(int ProductId, int Quantity, decimal UnitPrice);
