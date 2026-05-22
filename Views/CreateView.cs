using AssetTracking2.Models;
using AssetTracking2.Services;

namespace AssetTracking2.Views;

/// <summary>
/// Prompts the user for all required fields and creates a new asset.
/// </summary>
public static class CreateView
{
    public static void Show(AssetService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        ConsoleHelper.ClearScreen();
        Console.WriteLine($"{ConsoleHelper.Bold}Add New Asset{ConsoleHelper.Reset}");
        Console.WriteLine("  Input can be canceled on the second, third and fifth field by pressing Enter.\n");

        // ── Enum fields ──────────────────────────────────────────────
        AssetType assetType = ConsoleHelper.ReadEnum<AssetType>("Asset Type");

        // ── Required strings ─────────────────────────────────────────
        string? brand = ConsoleHelper.ProductValidator("  Brand: ");
        if (brand is null) { Cancelled(); return; }

        string? modelName = ConsoleHelper.ProductValidator("  Model Name: ");
        if (modelName is null) { Cancelled(); return; }

        // ── Date ─────────────────────────────────────────────────────
        DateTime? purchaseDate = ConsoleHelper.ReadPastDate("  Purchase Date (yyyy-MM-dd): ");
        if (purchaseDate is null) { Cancelled(); return; }

        // ── Decimal ──────────────────────────────────────────────────
        decimal? price = ConsoleHelper.ReadDecimalPositive("  Purchase Price (USD): ");
        if (price is null) { Cancelled(); return; }

        // ── Enum ─────────────────────────────────────────────────────
        OfficeLocation office = ConsoleHelper.ReadEnum<OfficeLocation>("Office Location");

        // ── Optional strings ─────────────────────────────────────────
        string serialNumber = ConsoleHelper.ReadRequiredString("  Serial Number: ");

        string employeeUsername = ConsoleHelper.ReadInput("  Employee Username (optional, Enter to skip): ");
        string? employeeUsernameNullable = string.IsNullOrWhiteSpace(employeeUsername) ? null : employeeUsername;

        DateTime warranty = ConsoleHelper.ReadAnyDate("  Warranty Expiration Date (yyyy-MM-dd): ");

        // ── Assemble and save ─────────────────────────────────────────
        Asset asset = new Asset
        {
            AssetType              = assetType,
            Brand                  = brand,
            ModelName              = modelName,
            PurchaseDate           = purchaseDate.Value,
            PurchasePriceUSD       = price.Value,
            OfficeLocation         = office,
            SerialNumber           = serialNumber,
            EmployeeUsername       = employeeUsernameNullable,
            WarrantyExpirationDate = warranty
        };

        try
        {
            service.AddAsset(asset);
            Console.WriteLine($"\n  {ConsoleHelper.Green}Asset added successfully.{ConsoleHelper.Reset}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n  {ConsoleHelper.Red}Failed to add asset: {ex.Message}{ConsoleHelper.Reset}");
        }

        ConsoleHelper.WaitForKeypress();
    }

    private static void Cancelled()
    {
        Console.WriteLine($"\n  {ConsoleHelper.Yellow}Cancelled.{ConsoleHelper.Reset}");
        ConsoleHelper.WaitForKeypress();
    }
}
