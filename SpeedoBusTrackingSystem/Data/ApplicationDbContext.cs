using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bus> Buses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bus>(entity =>
            {
                // No two buses may share a bus number.
                entity.HasIndex(b => b.BusNumber).IsUnique();

                // Store the status as readable text, e.g. "Running".
                entity.Property(b => b.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);
            });
        }
    }
}
