using AssetTracking2.Data;
using AssetTracking2.Helpers;
using AssetTracking2.Models;

namespace AssetTracking2;

public static class Program
{
    internal const int ExpectedLifetimeMonths = 36;
    internal const int ExpirationWarningMonths = 6;
    internal const int ExpirationCriticalMonths = 3;

    /// <summary>
    /// Maps each office location to its local currency code and USD-to-local conversion rate.
    /// Populated at startup via <see cref="CurrencyHelper.FetchLiveRates"/>.
    /// </summary>
    internal static Dictionary<OfficeLocation, (string Currency, decimal Rate)> CurrencyRates = [];

    public static async Task Main()
    {
        using MyDbContext context = new();
        Task warmupTask = Task.Run(() =>
        {
            try
            {
                // Warm up Db
                using MyDbContext warmUpContext = new();
                _ = warmUpContext.assets.FirstOrDefault();
            }
            catch
            {
                // Ignore warp-up errors
            }
        });

        CurrencyHelper.FetchLiveRates();
        Menu.WaitForKeypress();
        Console.WriteLine("Starting...");
        await warmupTask;
        Menu.Run(context);
    }
}

