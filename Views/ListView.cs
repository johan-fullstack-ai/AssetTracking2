using AssetTracking2.Helpers;
using AssetTracking2.Models;
using AssetTracking2.Services;

namespace AssetTracking2.Views;

/// <summary>
/// Displays a paginated list of all assets grouped by AssetType.
/// </summary>
public static class ListView
{
    // Reserve lines for: title (1), column header (1), separator (1), group headers (est. 3), footer (2).
    private const int ReservedRows = 8;
    private const int MinPageSize = 5;

    public static void Show(AssetService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        //int pageSize = Math.Max(MinPageSize, Console.WindowHeight - ReservedRows);
        int pageSize = 5; // Fixed page size for simplicity
        int page = 1;
        AssetType? lastTypeAcrossPages = null;

        while (true)
        {
            List<Asset> assets;
            try
            {
                assets = service.GetAssets(page, pageSize);
            }
            catch (InvalidOperationException ex)
            {
                ConsoleHelper.ClearScreen();
                Console.WriteLine($"  {ConsoleHelper.Red}Error loading assets: {ex.Message}{ConsoleHelper.Reset}");
                ConsoleHelper.WaitForKeypress();
                return;
            }

            ConsoleHelper.ClearScreen();
            Console.WriteLine($"{ConsoleHelper.Bold}All Assets — page {page}{ConsoleHelper.Reset}");

            if (assets.Count == 0 && page == 1)
            {
                Console.WriteLine("  No assets found.");
            }
            else if (assets.Count == 0)
            {
                // Stepped past the last page; show a friendly message and stay.
                Console.WriteLine("  No more assets.");
            }
            else
            {
                CurrencyHelper.ConvertPrices(assets);
                lastTypeAcrossPages = PrintGrouped(assets, lastTypeAcrossPages);

            }

            Console.WriteLine();
            Console.WriteLine("  (n) Next page   (p) Previous page   (q) Back to menu");
            var key = Console.ReadKey(true).Key;

            if(key == ConsoleKey.Q) return;

            if (key == ConsoleKey.N)
            {
                // Prefetch next page to see if it exists
                var next = service.GetAssets(page + 1, pageSize);
                if (next.Count > 0)
                    page++;
                else
                {
                    Console.WriteLine("  No more assets.");
                }
            }
            else if (key == ConsoleKey.P)
            {
                if (page > 1) page--;
            }

        }
    }

    private static AssetType? PrintGrouped(List<Asset> assets, AssetType? startType)
    {
        // Service already sorts by AssetType then PurchaseDate; just group for display.
        AssetType? currentType = startType;
        var groupBuffer = new List<Asset>();

        foreach (Asset a in assets)
        {
            if (a.AssetType != currentType)
            {
                FlushGroup(groupBuffer);
                groupBuffer.Clear();
                currentType = a.AssetType;
                Console.WriteLine($"\n  {ConsoleHelper.Cyan}{ConsoleHelper.Bold}{a.AssetType}{ConsoleHelper.Reset}");
            }

            groupBuffer.Add(a);
        }

        FlushGroup(groupBuffer);
        return currentType;
    }
    private static void FlushGroup(List<Asset> group)
    {
        if (group.Count > 0)
            AssetTablePrinter.PrintTable(group);
    }
}
