using AssetTracking2.Helpers;
using AssetTracking2.Models;
using AssetTracking2.Services;

namespace AssetTracking2.Views;

/// <summary>
/// Displays assets that are approaching or have reached end-of-life.
/// </summary>
public static class ReportView
{
    public static void Show(AssetService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        ConsoleHelper.ClearScreen();
        Console.WriteLine($"{ConsoleHelper.Bold}Report: Assets Near Expiration{ConsoleHelper.Reset}\n");

        List<Asset> assets;
        try
        {
            assets = service.GetAssetsNearExpiration();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  {ConsoleHelper.Red}Error loading report: {ex.Message}{ConsoleHelper.Reset}");
            ConsoleHelper.WaitForKeypress();
            return;
        }

        if (assets.Count == 0)
        {
            Console.WriteLine($"  {ConsoleHelper.Green}No assets are near expiration.{ConsoleHelper.Reset}");
        }
        else
        {
            CurrencyHelper.ConvertPrices(assets);
            // Service preserves the AssetType / PurchaseDate ordering; do not re-sort.
            AssetTablePrinter.PrintTable(assets);
        }

        Console.WriteLine();
        ConsoleHelper.WaitForKeypress();
    }
}
