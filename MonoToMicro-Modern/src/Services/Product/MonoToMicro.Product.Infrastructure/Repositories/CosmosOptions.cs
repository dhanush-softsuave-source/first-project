namespace MonoToMicro.Product.Infrastructure.Repositories;

public class CosmosOptions
{
    public const string SectionName = "Cosmos";

    public bool Enabled { get; set; }
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "partsunlimited";
    public string SpecsContainer { get; set; } = "product-specs";
    public bool UseLocalEmulator { get; set; }
}
