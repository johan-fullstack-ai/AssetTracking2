using AssetTracking2.Data;
using AssetTracking2.Helpers;
using AssetTracking2.Models;
using AssetTracking2.Services;
using AssetTracking2.Views;

namespace AssetTracking2;

/// <summary>
/// Top-level console menu. Owns the main loop and dispatches to views and services.
/// </summary>
public static class Menu
{
    // ANSI constants duplicated here so Menu has no dependency on the Views namespace helpers.
    private const string Magenta = "\x1b[95m";
    private const string Green = "\x1b[32m";
    private const string Yellow = "\x1b[33m";
    private const string Red = "\x1b[31m";
    private const string Bold = "\x1b[1m";
    private const string Reset = "\x1b[0m";

    public static void Run(MyDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        AssetService service = new AssetService(context);

        try
        {
            while (true)
            {
                ShowMenu();
                char choice = Console.ReadKey(true).KeyChar;

                switch (choice)
                {
                    case '1': SeedData(context); break;
                    case '2': CreateView.Show(service); break;
                    case '3': ListView.Show(service); break;
                    case '4': UpdateView.Show(service); break;
                    case '5': SearchFlow(service); break;
                    case '6': DeleteView.Show(service); break;
                    case '7': ReportView.Show(service); break;
                    case '8': return;
                    default:
                        Console.WriteLine($"  {Red}Invalid choice.{Reset}");
                        WaitForKeypress("Press any key to try again...");
                        break;
                }
            }
        }
        finally
        {
            Console.CursorVisible = true;
            Console.Write(Reset);
        }
    }

    // ── Menu screen ────────────────────────────────────────────────

    private static void ShowMenu()
    {
        ClearScreen();
        Console.WriteLine($"{Bold}Asset Tracking 2{Reset}");
        Console.WriteLine();
        Console.WriteLine("  Pick an option:");
        WriteMenuOption('1', "Reset and seed data");
        WriteMenuOption('2', "Add asset manually");
        WriteMenuOption('3', "Show all assets");
        WriteMenuOption('4', "Update asset");
        WriteMenuOption('5', "Search asset by model");
        WriteMenuOption('6', "Delete asset");
        WriteMenuOption('7', "Report: assets near expected expiration");
        WriteMenuOption('8', "Exit");
        Console.WriteLine();
    }

    // ── Action flows ───────────────────────────────────────────────

    private static void SeedData(MyDbContext context)
    {
        ClearScreen();
        Console.WriteLine($"{Bold}Reset and Seed Data{Reset}\n");

        string jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "seeddata.json");
        SeedDataLoader loader = new SeedDataLoader(context);
        int count = loader.ResetAndSeed(jsonPath);

        if (count > 0)
            Console.WriteLine($"  {Green}Seeded asset(s) successfully.{Reset}");
        else
            Console.WriteLine($"  {Yellow}Seeding completed with 0 records (check error output above).{Reset}");

        WaitForKeypress();
    }

    private static void SearchFlow(AssetService service)
    {
        ClearScreen();
        Console.WriteLine($"{Bold}Search Asset by Model{Reset}\n");

        Console.Write("  Model substring (Enter to cancel): ");
        Console.CursorVisible = true;
        string query = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(query)) return;

        List<Asset> results;
        try
        {
            results = service.SearchByModel(query);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  {Red}Error: {ex.Message}{Reset}");
            WaitForKeypress();
            return;
        }

        Console.WriteLine();
        if (results.Count == 0)
            Console.WriteLine($"  {Yellow}No assets found matching '{query}'.{Reset}");
        else
        {

            CurrencyHelper.ConvertPrices(results);
            AssetTablePrinter.PrintTable(results);
        }
        Console.WriteLine();
        WaitForKeypress();
    }

    // ── Private helpers ────────────────────────────────────────────

    private static void ClearScreen()
    {
        Console.Clear();
        Console.SetCursorPosition(0, 0);
        Console.CursorVisible = false;
    }

    private static void WriteMenuOption(char key, string label)
    {
        Console.WriteLine($"  ({Magenta}{key}{Reset}) {label}");
    }

    public static void WaitForKeypress(string message = "Press any key to continue...")
    {
        Console.CursorVisible = false;
        Console.WriteLine(message);
        _ = Console.ReadKey(true);
    }
}
