using System;
using System.Globalization;
using AssetTracking2.Models;
using AssetTracking2.Services;

namespace AssetTracking2.Views;

/// <summary>
/// Asks for an asset ID, confirms with the user, then deletes the asset.
/// </summary>
public static class DeleteView
{
    public static void Show(AssetService service)
    {
        ArgumentNullException.ThrowIfNull(service);

        ConsoleHelper.ClearScreen();
        Console.WriteLine($"{ConsoleHelper.Bold}Delete Asset{ConsoleHelper.Reset}\n");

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

        // Show a brief summary so the user knows exactly what will be deleted.
        Console.WriteLine($"\n  ID: {asset.Id}  |  {asset.AssetType}  |  {asset.Brand} {asset.ModelName}");
        Console.WriteLine($"  Office: {asset.OfficeLocation}  |  Purchased: {asset.PurchaseDate:yyyy-MM-dd}");
        Console.WriteLine();
        Console.Write($"  Delete asset {id}? (y/N): ");
        Console.CursorVisible = true;
        char confirm = Console.ReadKey(true).KeyChar;
        Console.CursorVisible = false;
        Console.WriteLine();

        if (confirm is 'y' or 'Y')
        {
            try
            {
                service.DeleteAsset(id);
                Console.WriteLine($"  {ConsoleHelper.Green}Asset {id} deleted.{ConsoleHelper.Reset}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  {ConsoleHelper.Red}Failed to delete: {ex.Message}{ConsoleHelper.Reset}");
            }
        }
        else
        {
            Console.WriteLine($"  {ConsoleHelper.Yellow}Deletion cancelled.{ConsoleHelper.Reset}");
        }

        ConsoleHelper.WaitForKeypress();
    }
}
