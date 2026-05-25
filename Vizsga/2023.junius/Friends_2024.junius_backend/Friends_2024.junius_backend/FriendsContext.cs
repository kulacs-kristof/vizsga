using Microsoft.EntityFrameworkCore;
using System.Security.Policy;

namespace Friends_2024.junius_backend
{
    public class FriendsContext : DbContext
    {
        public DbSet<Season> Seasons { get; set; }
        public DbSet<Episode> Episodes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL("server=localhost;database=friends;uid=root;pwd=;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Season>().HasData(
                new Season { id= 1, season = "first",years = "1994 - 1995" },
                new Season { id= 2, season = "second",years = "1995 - 1996" },
                new Season { id= 3, season = "third",years = "1996 - 1997" }
            );

            modelBuilder.Entity<Episode>().HasData(
                new Episode { id = 701,url="", name = "The One Where Monica Gets a Roommate", seasonId = 1, number = 1, runtime = 30, image_medium = "https://bgs.jedlik.eu/no_image.png", image_original = "https://bgs.jedlik.eu/no_image.png", summary = "" },
                new Episode { id = 702, url = "", name = "The One with the Sonogram at the End", seasonId = 1, number = 2, runtime = 30, image_medium = "https://bgs.jedlik.eu/no_image.png", image_original = "https://bgs.jedlik.eu/no_image.png", summary = "" },
                new Episode { id = 703, url = "", name = "The One with the Thumb", seasonId = 1, number = 3, runtime = 30, image_medium = "https://bgs.jedlik.eu/no_image.png", image_original = "https://bgs.jedlik.eu/no_image.png", summary = "" }
            );

            modelBuilder.Entity<Episode>().HasIndex(e => e.seasonId);
        }
    }
}
