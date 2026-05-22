using System.ComponentModel.DataAnnotations.Schema; // For [NotMapped] attribute

namespace AssetTracking2.Models;

public enum AssetType
{
    Laptop,
    Desktop,
    Mobile,
    Tablet,
    OfficeEquipment
}
public enum OfficeLocation
{
    Sweden,
    Spain,
    USA
}

public class Asset
{
    // Parameterless constructor required by EF Core
    public Asset() { }

    public int Id { get; set; }
    public AssetType AssetType { get; set; }

    public string Brand { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePriceUSD { get; set; }
    public OfficeLocation OfficeLocation { get; set; }

    public string SerialNumber { get; set; } = string.Empty;

    public string? EmployeeUsername { get; set; }    // optional
    public DateTime WarrantyExpirationDate { get; set; }

    // Calculated fields (not stored in DB)
    [NotMapped]
    public decimal LocalPrice { get; set; }

    [NotMapped]
    public string LocalCurrency { get; set; } = string.Empty;
}
