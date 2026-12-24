namespace MonoToMicro.Ordering.Infrastructure.Persistence;

public class CosmosOptions
{
    public const string SectionName = "Cosmos";

    public bool Enabled { get; set; }
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "partsunlimited";
    public string CartsContainer { get; set; } = "carts";
    public bool UseLocalEmulator { get; set; }
}
