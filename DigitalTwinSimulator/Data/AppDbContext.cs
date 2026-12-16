using DigitalTwinSimulator.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalTwinSimulator.Data
{
    public class AppDbContext : DbContext
    {
        // The constructor takes DbContextOptions and passes them to the base DbContext class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // This becomes the table "SensorReadings" in the database
        public DbSet<SensorData> SensorReadings { get; set; }

    }
}
