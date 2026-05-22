using AssetTracking2.Models;
using AssetTracking2.Services;
using System.Globalization;

namespace AssetTracking2.Views;

/// <summary>
/// Lets the user select an asset by ID, edit individual fields, and save.
/// </summary>
public static class UpdateView
{
    public static void Show(AssetService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        ConsoleHelper.ClearScreen();
        Console.WriteLine($"{ConsoleHelper.Bold}Update Asset{ConsoleHelper.Reset}\n");

        Console.Write("  Asset ID (Enter to cancel): ");
        Console.CursorVisible = true;
        string? idInput = Console.ReadLine()?.Trim();
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(idInput)) return;

        if (!int.TryParse(idInput, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
        {
            Console.WriteLine($"  {ConsoleHelper.Red}Invalid ID.{ConsoleHelper.Reset}");
            ConsoleHelper.WaitForKeypress();
            return;
        }

        // Fetch a live copy of the asset so edits operate on a tracked entity.
        Asset? asset;
        try
        {
            asset = service.FindById(id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  {ConsoleHelper.Red}Error: {ex.Message}{ConsoleHelper.Reset}");
            ConsoleHelper.WaitForKeypress();
            return;
        }

        if (asset is null)
        {
            Console.WriteLine($"  {ConsoleHelper.Red}Asset with ID {id} not found.{ConsoleHelper.Reset}");
            ConsoleHelper.WaitForKeypress();
            return;
        }

        // Edit loop: redraw on each iteration so current values stay visible.
        while (true)
        {
            ConsoleHelper.ClearScreen();
            Console.WriteLine($"{ConsoleHelper.Bold}Editing Asset ID {asset.Id}{ConsoleHelper.Reset}\n");
            Console.WriteLine($"  1. Type                 ({asset.AssetType})");
            Console.WriteLine($"  2. Brand                ({asset.Brand})");
            Console.WriteLine($"  3. Model Name           ({asset.ModelName})");
            Console.WriteLine($"  4. Purchase Date        ({asset.PurchaseDate:yyyy-MM-dd})");
            Console.WriteLine($"  5. Purchase Price (USD) ({asset.PurchasePriceUSD})");
            Console.WriteLine($"  6. Office Location      ({asset.OfficeLocation})");
            Console.WriteLine($"  7. Serial Number        ({asset.SerialNumber})");
            Console.WriteLine($"  8. Employee Username    ({asset.EmployeeUsername ?? "-"})");
            Console.WriteLine($"  9. Warranty Expiry      ({asset.WarrantyExpirationDate:yyyy-MM-dd})");
            Console.WriteLine($"\n  s. Save and return");
            Console.WriteLine($"  q. Quit to main menu");
            Console.WriteLine();

            string choice = ConsoleHelper.ReadInput("  Choice: ").ToLowerInvariant();

            switch (choice)
            {
                case "1":
                    AssetType? newType = ConsoleHelper.ReadEnumOptional("Asset Type", asset.AssetType);
                    if (newType.HasValue) asset.AssetType = newType.Value;
                    break;

                case "2":
                    string brand = ConsoleHelper.ReadInput($"  Brand (Enter to keep '{asset.Brand}'): ");
                    if (!string.IsNullOrWhiteSpace(brand)) asset.Brand = brand;
                    break;

                case "3":
                    string model = ConsoleHelper.ReadInput($"  Model Name (Enter to keep '{asset.ModelName}'): ");
                    if (!string.IsNullOrWhiteSpace(model)) asset.ModelName = model;
                    break;

                case "4":
                    DateTime? pd = ConsoleHelper.ReadPastDate($"  Purchase Date (Enter to keep {asset.PurchaseDate:yyyy-MM-dd}): ");
                    if (pd.HasValue) asset.PurchaseDate = pd.Value;
                    break;

                case "5":
                    decimal? price = ConsoleHelper.ReadDecimalPositive($"  Purchase Price USD (Enter to keep {asset.PurchasePriceUSD}): ");
                    if (price.HasValue) asset.PurchasePriceUSD = price.Value;
                    break;

                case "6":
                    OfficeLocation? loc = ConsoleHelper.ReadEnumOptional("Office Location", asset.OfficeLocation);
                    if (loc.HasValue) asset.OfficeLocation = loc.Value;
                    break;

                case "7":
                    string serial = ConsoleHelper.ReadInput($"  Serial Number (Enter to keep '{asset.SerialNumber}'): ");
                    if (!string.IsNullOrWhiteSpace(serial)) asset.SerialNumber = serial;
                    break;

                case "8":
                    string emp = ConsoleHelper.ReadInput($"  Employee Username (write - to make blank, Enter to keep '{asset.EmployeeUsername ?? "-"}'): ");
                    if (!string.IsNullOrWhiteSpace(emp) && emp != "-") asset.EmployeeUsername = emp;
                    else if (emp == "-") asset.EmployeeUsername = null;
                    break;

                case "9":
                    DateTime? warranty = ConsoleHelper.ReadAnyDate($"  Warranty Expiry (Enter to keep {asset.WarrantyExpirationDate:yyyy-MM-dd}): ");
                    if (warranty.HasValue) asset.WarrantyExpirationDate = warranty.Value;
                    break;

                case "s":
                    SaveAsset(service, asset);
                    return;

                case "q":
                    Console.WriteLine($"  {ConsoleHelper.Yellow}Changes, if any, were discarded.{ConsoleHelper.Reset}");
                    ConsoleHelper.WaitForKeypress();
                    return;

                default:
                    Console.WriteLine($"  {ConsoleHelper.Red}Invalid choice.{ConsoleHelper.Reset}");
                    ConsoleHelper.WaitForKeypress("Press any key to try again...");
                    break;
            }
        }
    }

    private static void SaveAsset(AssetService service, Asset asset)
    {
        try
        {
            service.UpdateAsset(asset);
            Console.WriteLine($"\n  {ConsoleHelper.Green}Asset updated successfully.{ConsoleHelper.Reset}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n  {ConsoleHelper.Red}Failed to save: {ex.Message}{ConsoleHelper.Reset}");
        }

        ConsoleHelper.WaitForKeypress();
    }
}
