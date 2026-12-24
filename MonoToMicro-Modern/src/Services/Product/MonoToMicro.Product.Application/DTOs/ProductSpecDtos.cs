namespace MonoToMicro.Product.Application.DTOs;

public record VehicleFitment(string Make, string Model, int YearFrom, int YearTo);

/// <summary>
/// Document-shaped DTO matching an Azure Cosmos DB 'product-specs' document (id = SkuNumber, pk = CategoryId).
/// </summary>
public record ProductSpecDocument(
    string Id,
    string CategoryId,
    Dictionary<string, object?> Specs,
    List<VehicleFitment> CompatibleVehicles,
    DateTime UpdatedAtUtc);

public record UpsertProductSpecRequest(
    Dictionary<string, object?> Specs,
    List<VehicleFitment> CompatibleVehicles);
