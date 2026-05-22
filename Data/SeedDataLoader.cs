using AssetTracking2.Models; // for Asset
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AssetTracking2.Data;

public class SeedDataLoader
{
    private readonly MyDbContext _context;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    internal SeedDataLoader(MyDbContext context)
    {
        _context = context;
    }
    public int ResetAndSeed(string jsonPath)
    {
        try
        {
            // Ensure the database is created before seeding data.
            _ = _context.Database.EnsureCreated();
            // Read the JSON file content.
            string jsonContent = File.ReadAllText(jsonPath);
            // Deserialize the JSON content into a list of Asset objects; converting to enums from strings.

            List<Asset> assetsList = JsonSerializer.Deserialize<List<Asset>>(jsonContent, _jsonOptions) ?? [];

            // Validate the most important required fields for each asset and do it locally.
            foreach (Asset assetItem in assetsList)
            {
                if (string.IsNullOrWhiteSpace(assetItem.Brand) ||
                    string.IsNullOrWhiteSpace(assetItem.ModelName) ||
                    assetItem.PurchaseDate == default ||
                    assetItem.PurchaseDate > DateTime.Today || // no future dates
                    assetItem.PurchasePriceUSD <= 0 ||
                    !Enum.IsDefined(assetItem.OfficeLocation) || // OfficeLocation must be valid
                    !Enum.IsDefined(assetItem.AssetType))        // AssetType must be valid
                {
                    throw new InvalidDataException(
                        $"Asset with ID {assetItem.Id} has missing or invalid required fields.");
                }
            }
            // Remove all existing records from the Assets table.
            _context.assets.RemoveRange(_context.assets);

            ReseedTableIdentity();

            // Add the new assets to the context and save changes to the database.
            _context.assets.AddRange(assetsList);
            return _context.SaveChanges(); // Returns the number of state entries written to the database.
        }
        catch (FileNotFoundException ex)
        {
            Console.Error.WriteLine($"Error: The file '{jsonPath}' was not found. {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.Error.WriteLine($"Error: Failed to deserialize JSON content. {ex.Message}");
        }
        catch (InvalidDataException ex)
        {
            Console.Error.WriteLine($"Error: Data validation failed. {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
        return 0; // Return 0 if an error occurred or no records were inserted.

        // Run raw SQL to reset the Identity counter
        // 1. Get the actual table name dynamically from the DbContext's model metadata
        // 2. runs the command safely, using string interpolation to insert the table name, and discarding the return value since we don't need it.
        void ReseedTableIdentity()
        {
            string? tableName = _context.assets.EntityType.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                _ = _context.Database.ExecuteSqlInterpolated($"DBCC CHECKIDENT ({tableName}, RESEED, 0);");
            }
        }
    }
}