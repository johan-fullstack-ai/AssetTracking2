using System;

namespace AssetTracking2.Helpers
{
    internal static class StatusHelper
    {
        /// <summary>
        /// Returns the number of full calendar months between <paramref name="start"/> and <paramref name="end"/>.
        /// Returns 0 when end precedes start.
        /// </summary>
        public static int MonthsBetween(DateTime start, DateTime end)
        {
            if (end < start)
            {
                return 0;
            }

            int months = (end.Year - start.Year) * 12 + (end.Month - start.Month);

            // Subtract one if the end day hasn't yet reached the start day in the final month.
            if (end.Day < start.Day)
            {
                months--;
            }

            return months;
        }

        /// <summary>
        /// Returns a traffic-light status string for an asset based on how much of its expected
        /// lifetime remains relative to today.
        /// </summary>
        public static string GetStatus(DateTime purchaseDate, int expectedLifetimeMonths)
        {
            int monthsElapsed = MonthsBetween(purchaseDate, DateTime.Today);
            int remaining = expectedLifetimeMonths - monthsElapsed;

            if (remaining < Program.ExpirationCriticalMonths)
            {
                return "RED";
            }

            if (remaining < Program.ExpirationWarningMonths)
            {
                return "YELLOW";
            }

            return "OK";
        }

        /// <summary>
        /// Returns the earliest purchase date that still falls within the expiration-warning window.
        /// Assets purchased on or before this date are candidates for the "near expiration" report.
        /// </summary>
        public static DateTime CalculateExpirationCutoffDate()
        {
            // Subtract the months that are considered "safe" (total lifetime minus the warning buffer)
            // so that only assets approaching or past expiration are returned.
            return DateTime.Today.AddMonths(-(Program.ExpectedLifetimeMonths - Program.ExpirationWarningMonths));
        }
    }
}
