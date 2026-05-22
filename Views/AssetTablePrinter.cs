
using AssetTracking2.Helpers;
using AssetTracking2.Models;
using System.Globalization;


namespace AssetTracking2.Views;

/// <summary>
/// Shared table-printing logic used by ListView and ReportView.
/// With dynamic-column-width style.
/// </summary>
internal static class AssetTablePrinter
{
    // Column order: ID, Asset (Type), Office, Brand, Model, USD, Local Price, Purchase Date, Status
    private static readonly string[] Headers =
        ["ID", "Type", "Office", "Brand", "Model", "USD", "Local Price", "Purchase Date", "Status"];

    private const double WidthMultiplier = 1.5;
    private const int StatusPad = 2;  // extra padding so colored status text aligns correctly

    internal static void PrintTable(List<Asset> assets)
    {
        if (assets.Count == 0)
        {
            Console.WriteLine("  (no assets to display)");
            return;
        }

        int[] widths = ComputeWidths(assets);

        PrintHeader(widths);
        PrintRows(assets, widths);
    }

    // ── Private helpers ────────────────────────────────────────────

    private static int[] ComputeWidths(List<Asset> assets)
    {
        int[] widths = new int[Headers.Length];
        for (int col = 0; col < Headers.Length; col++)
        {
            List<string> columnValues = BuildColumnValues(col, assets);
            widths[col] = (int)Math.Ceiling(columnValues.Max(s => s.Length) * WidthMultiplier);
        }

        return widths;
    }

    private static List<string> BuildColumnValues(int col, List<Asset> assets)
    {
        List<string> values = new List<string>(assets.Count + 1) { Headers[col] };
        foreach (Asset a in assets)
        {
            values.Add(CellValue(col, a));
        }

        return values;
    }

    private static string CellValue(int col, Asset a)
    {
        return col switch
        {
            0 => a.Id.ToString(System.Globalization.CultureInfo.InvariantCulture), // Integers as strings should be culture-invariant for consistent formatting
            1 => a.AssetType.ToString(),
            2 => a.OfficeLocation.ToString(),
            3 => a.Brand,
            4 => a.ModelName,
            5 => a.PurchasePriceUSD.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
            6 => string.IsNullOrEmpty(a.LocalCurrency) ? "-" : $"{a.LocalCurrency} {a.LocalPrice.ToString("F2", CultureInfo.InvariantCulture)}",
            7 => a.PurchaseDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            8 => StatusHelper.GetStatus(a.PurchaseDate, Program.ExpectedLifetimeMonths),
            _ => string.Empty
        };
    }

    private static void PrintHeader(int[] w)
    {
        Console.WriteLine();
        Console.Write(ConsoleHelper.Bold);
        for (int col = 0; col < Headers.Length; col++)
            Console.Write(Headers[col].PadRight(w[col]));
        Console.WriteLine(ConsoleHelper.Reset);
        Console.WriteLine(new string('\u2500', w.Sum()));
    }

    private static void PrintRows(List<Asset> assets, int[] w)
    {
        foreach (Asset a in assets)
        {
            string status = StatusHelper.GetStatus(a.PurchaseDate, Program.ExpectedLifetimeMonths);
            string color = ConsoleHelper.StatusColor(status);

            for (int col = 0; col < Headers.Length - 1; col++)
                Console.Write(CellValue(col, a).PadRight(w[col]));

            // Status column: apply color, print, then reset.
            Console.Write(color);
            Console.Write(status.PadRight(w[Headers.Length - 1] + StatusPad));
            Console.WriteLine(ConsoleHelper.Reset);
        }
    }
}
