using Microsoft.EntityFrameworkCore;
using AssetTracking2.Data;
using AssetTracking2.Helpers;
using AssetTracking2.Models;

namespace AssetTracking2.Services;

/// <summary>
/// Business logic layer; coordinates operations on Assets.
/// Could be used via DI as a scoped service.
/// </summary>
public class AssetService
{
    private readonly MyDbContext _context;

    public AssetService(MyDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    // CRUD-operations

    // -------------------------
    // Read, i.e. GetAssets
    // -------------------------

    /// <summary>
    /// Returns all assets, sorted by AssetType then PurchaseDate.
    /// Use this for small datasets or administrative views.
    /// </summary>
    public List<Asset> GetAssets()
    {
        try
        {
            return _context.assets
                .OrderBy(a => a.AssetType)
                .ThenBy(a => a.PurchaseDate)
                .ToList();
        }
        catch (Exception ex)
        {
            // Surface a clear message for callers while preserving original exception for diagnostics.
            throw new InvalidOperationException("Failed to retrieve assets from the database.", ex);
        }
    }

    /// <summary>
    /// Returns a single page of assets, sorted by AssetType then PurchaseDate.
    /// Page numbers are 1-based. If page or pageSize are invalid, an ArgumentException is thrown.
    /// </summary>
    public List<Asset> GetAssets(int page, int pageSize)
    {
        if (page <= 0) throw new ArgumentException("Page number must be greater than zero.", nameof(page));
        if (pageSize <= 0) throw new ArgumentException("Page size must be greater than zero.", nameof(pageSize));

        try
        {
            return _context.assets
                .OrderBy(a => a.AssetType)
                .ThenBy(a => a.PurchaseDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to retrieve paged assets from the database.", ex);
        }
    }

    // -------------------------
    // Create
    // -------------------------

    /// <summary>
    /// Adds a new asset to the database.
    /// Performs basic validation and throws InvalidDataException for invalid input.
    /// </summary>
    public void AddAsset(Asset newAsset)
    {
        ArgumentNullException.ThrowIfNull(newAsset);

        // Basic validation: keep consistent with seeding rules
        if (string.IsNullOrWhiteSpace(newAsset.Brand) ||
            string.IsNullOrWhiteSpace(newAsset.ModelName) ||
            newAsset.PurchaseDate == default ||
            newAsset.PurchaseDate > DateTime.Today ||
            newAsset.PurchasePriceUSD <= 0 ||
            !Enum.IsDefined(newAsset.OfficeLocation) ||
            !Enum.IsDefined(newAsset.AssetType))
        {
            throw new InvalidDataException("New asset has missing or invalid required fields.");
        }

        try
        {
            _context.assets.Add(newAsset);
            _context.SaveChanges();
        }
        catch (DbUpdateException dbEx)
        {
            throw new InvalidOperationException("Database update failed while adding a new asset.", dbEx);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Unexpected error while adding a new asset.", ex);
        }
    }

    /// <summary>
    /// Returns a single asset by id, or null if not found.
    /// </summary>
    public Asset? FindById(int id)
    {
        if (id <= 0) throw new ArgumentException("Id must be greater than zero.", nameof(id));

        try
        {
            return _context.assets.FirstOrDefault(a => a.Id == id);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to retrieve asset from the database.", ex);
        }
    }

    // -------------------------
    // Update
    // -------------------------

    /// <summary>
    /// Saves all changes to an (already-tracked or) detached asset entity.
    /// Call this after mutating properties on an asset returned by FindById.
    /// </summary>
    public void UpdateAsset(Asset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        try
        {
            // Ensure we get a tracked entity even if global QueryTrackingBehavior is NoTracking, for concurrency control
            Asset existing = _context.assets.Find(asset.Id) ?? throw new InvalidOperationException("Asset not found.");

            ApplyAssetChanges(asset, existing);
            _context.assets.Attach(asset);
            _context.Entry(asset).State = EntityState.Modified;
            _context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // Concurrency conflict (rowversion/timestamp) — bubble up a clear error
            throw new InvalidOperationException("Concurrency conflict updating asset.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to update asset.", ex);
        }

        static void ApplyAssetChanges(Asset asset, Asset existing)
        {
            // Apply truncation if needed, for security, and assignments
            existing.AssetType = asset.AssetType;
            existing.Brand = Truncate(asset.Brand, 50);
            existing.ModelName = Truncate(asset.ModelName, 50);
            existing.PurchaseDate = asset.PurchaseDate;
            existing.PurchasePriceUSD = asset.PurchasePriceUSD;
            existing.OfficeLocation = asset.OfficeLocation;
            existing.SerialNumber = Truncate(asset.SerialNumber, 50);
            existing.EmployeeUsername = !string.IsNullOrEmpty(asset.EmployeeUsername) ? Truncate(asset.EmployeeUsername, 50) : asset.EmployeeUsername; // Only truncate if not null or empty, otherwise preserve null to allow clearing the field
            existing.WarrantyExpirationDate = asset.WarrantyExpirationDate;
        }
    }

    // Truncate helper
    private static string Truncate(string? value, int maxLength)
    {
        if ((value ?? string.Empty).Length > maxLength)
        {
            value = (value ?? string.Empty)[..maxLength]; // safe truncation with null-coalescing to avoid exceptions, though ideally validation should prevent this case
        }
        return value ?? string.Empty; // Really ensure we never return null
    }


    // -------------------------
    // Delete
    // -------------------------

    /// <summary>
    /// Deletes an asset by id. Throws KeyNotFoundException if the asset does not exist.
    /// </summary>
    public void DeleteAsset(int id)
    {
        if (id <= 0) throw new ArgumentException("Id must be greater than zero.", nameof(id));

        try
        {
            Asset? asset = _context.assets.FirstOrDefault(a => a.Id == id) ?? throw new KeyNotFoundException($"Asset with ID {id} not found.");

            _context.assets.Remove(asset);
            _context.SaveChanges();
        }
        catch (DbUpdateException dbEx)
        {
            throw new InvalidOperationException("Database update failed while deleting the asset.", dbEx);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to delete asset.", ex);
        }
    }

    // -------------------------
    // search / aggregates / reports
    // -------------------------

    /// <summary>
    /// Searches assets by model name (case-insensitive, contains).
    /// Returns results sorted by AssetType then PurchaseDate.
    /// </summary>
    public List<Asset> SearchByModel(string modelQuery)
    {
        if (string.IsNullOrWhiteSpace(modelQuery)) return new List<Asset>();

        try
        {
            return _context.assets
                .Where(a => EF.Functions.Like(a.ModelName, $"%{modelQuery}%"))
                .OrderBy(a => a.AssetType)
                .ThenBy(a => a.PurchaseDate)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to search assets by model.", ex);
        }
    }

    /// <summary>
    /// Returns a simple count of assets for the given office location.
    /// </summary>
    public int CountByOffice(OfficeLocation officeLocation)
    {
        try
        {
            return _context.assets.Count(a => a.OfficeLocation == officeLocation);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to count assets by office location.", ex);
        }
    }

    /// <summary>
    /// Returns assets that are within the expiration warning window or already expired.
    /// </summary>
    public List<Asset> GetAssetsNearExpiration()
    {
        try
        {
            // Use a date-based cutoff rather than per-row month arithmetic so the
            // filter can be pushed to the database as a simple column comparison.
            DateTime cutoffDate = StatusHelper.CalculateExpirationCutoffDate();

            // cutoff for assets that have already exceeded the full expected lifetime
            DateTime expiredCutoff = DateTime.Today.AddMonths(-Program.ExpectedLifetimeMonths);

            List<Asset> assetItems = _context.assets
                .Where(a => a.PurchaseDate != default
                         && a.PurchaseDate < cutoffDate // Older than the warning cutoff, i.e. within the warning window or already expired
                         && a.PurchaseDate >= expiredCutoff) // Including asset life time old assets, but excluding those that have already exceeded the full expected lifetime
                .OrderBy(a => a.AssetType)
                .ThenBy(a => a.PurchaseDate)
                .ToList();

            return assetItems;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to retrieve assets near expiration.", ex);
        }
    }
}
