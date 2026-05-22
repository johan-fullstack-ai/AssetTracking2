using Microsoft.EntityFrameworkCore;
using AssetTracking2.Models;
//using System.Linq;
//using System.Runtime.ConstrainedExecution;
//using System.Text;
//using System.Threading.Tasks;

namespace AssetTracking2.Data;

public class MyDbContext : DbContext
{
    private readonly string connectionString = "Server=.\\SQLEXPRESS;Database=assets;Trusted_Connection=True;TrustServerCertificate=True";

    public DbSet<Asset> assets { get; set; } // Create a DBSet for the assets table in the database.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Initializing the DB connection (we're explicitly discarding the return value of UseSqlServer and UseQueryTrackingBehavior because they return the optionsBuilder, but we don't need it here since we're just configuring it.)
        _ = optionsBuilder
            .UseSqlServer(connectionString)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking); // When you’re mostly reading, tracking is somewhat wasted overhead and can lead to memory leaks if you’re not careful. So we turn it off. 
    }
}