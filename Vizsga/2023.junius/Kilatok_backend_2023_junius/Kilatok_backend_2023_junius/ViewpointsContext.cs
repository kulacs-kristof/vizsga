using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore;

namespace Kilatok_backend_2023_junius
{
    public class ViewpointsContext : DbContext
    {
        public DbSet<Location> locations { get; set; }
        public DbSet<Viewpoint> viewpoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL("server=localhost;database=viewpoints;uid=root;pwd=;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Location>().HasData(
                new Location() {id=1, locationName="sdds"}
            );

            modelBuilder.Entity<Location>().HasIndex(h => h.locationName).IsUnique();

            modelBuilder.Entity<Viewpoint>().HasData(
                new Viewpoint() { id = 1, built=DateTime.Parse("2022.12.12"), description="sds", height=2.2, imageUrl="ssd", location=1, mountain="sdsd", viewpointName="dsdssda"}
            );

            modelBuilder.Entity<Viewpoint>().HasIndex(h => h.height).IsUnique();
        }
    }
}
