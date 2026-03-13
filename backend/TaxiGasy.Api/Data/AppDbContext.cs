using Microsoft.EntityFrameworkCore;
using TaxiGasy.Api.Models;

namespace TaxiGasy.Api.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DriverLocation>()
                .Property(d => d.Location)
                .HasColumnType("geography (point)");
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<DriverLocation> DriverLocations { get; set; }
    }
}