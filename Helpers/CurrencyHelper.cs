using AssetTracking2.Models;
using System.Globalization;
using System.Xml;

namespace AssetTracking2.Helpers;

internal static class CurrencyHelper
{
    private const string EcbFeedUrl = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";

    /// <summary>
    /// Fetches live USD-based exchange rates from the ECB daily XML feed.
    /// Falls back to hardcoded rates if the feed is unreachable or malformed.
    /// </summary>
    /// <returns>
    /// A dictionary mapping each <see cref="OfficeLocation"/> to its local currency code and
    /// the USD-to-local conversion rate.
    /// </returns>
    public static void FetchLiveRates()
    {
        try
        {
            Console.WriteLine("Trying to get live exchange rates from ECB...");

            // ECB publishes all rates relative to EUR; derive USD-based rates after parsing.
            Dictionary<string, decimal> eurRates = ParseEurRatesFromFeed();

            decimal eurToUsd = eurRates["USD"];

            Program.CurrencyRates[OfficeLocation.Sweden] = ("SEK", Math.Round(eurRates["SEK"] / eurToUsd, 8));
            Program.CurrencyRates[OfficeLocation.Spain] = ("EUR", Math.Round(1m / eurToUsd, 8));
            Program.CurrencyRates[OfficeLocation.USA] = ("USD", 1m);

            Console.WriteLine("Live exchange rates fetched from ECB.");
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not fetch live rates: {ex.Message}");
            Console.WriteLine("Using fallback rates.");

            // Fallback rates (as of 2026-03-26)
            Program.CurrencyRates[OfficeLocation.Sweden] = ("SEK", 9.44588533m);
            Program.CurrencyRates[OfficeLocation.Spain] = ("EUR", 0.86759065m);
            Program.CurrencyRates[OfficeLocation.USA] = ("USD", 1m);
        }
    }

    /// <summary>
    /// Populates <see cref="Asset.LocalCurrency"/> and <see cref="Asset.LocalPrice"/> for every
    /// asset in <paramref name="assets"/> using the rates stored in <see cref="Program.CurrencyRates"/>.
    /// </summary>
    public static void ConvertPrices(List<Asset> assets)
    {
        ArgumentNullException.ThrowIfNull(assets);

        foreach (Asset asset in assets)
        {
            if (!Program.CurrencyRates.TryGetValue(asset.OfficeLocation, out var entry))
            {
                // Skip assets whose office has no mapped rate rather than throwing at runtime.
                continue;
            }

            asset.LocalCurrency = entry.Currency;
            asset.LocalPrice = Math.Round(asset.PurchasePriceUSD * entry.Rate, 2);
        }
    }

    // -------------------------
    // Private helpers
    // -------------------------

    private static Dictionary<string, decimal> ParseEurRatesFromFeed()
    {
        var eurRates = new Dictionary<string, decimal>(StringComparer.Ordinal);

        using var reader = new XmlTextReader(EcbFeedUrl);
        while (reader.Read())
        {
            if (reader.NodeType != XmlNodeType.Element)
            {
                continue;
            }

            while (reader.MoveToNextAttribute())
            {
                if (reader.Name != "currency")
                {
                    continue;
                }

                string currencyCode = reader.Value;
                // The very next attribute on the same element is the rate value.
                reader.MoveToNextAttribute();
                decimal rate = decimal.Parse(reader.Value, CultureInfo.InvariantCulture);
                eurRates[currencyCode] = rate;
            }
        }

        return eurRates;
    }
}
