using Microsoft.EntityFrameworkCore;
using VideoGamesCatalogue_CoreWebApi.Models;

namespace VideoGamesCatalogue_CoreWebApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Games> Games { get; set; }
        public DbSet<Platforms> Platforms { get; set; }
        public DbSet<Genres> Genres { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    // Configure relationships and constraints if needed
        //    modelBuilder.Entity<Game>()
        //        .HasOne(g => g.Platform)
        //        .WithMany(p => p.Games)
        //        .HasForeignKey(g => g.PlatformId);
        //    modelBuilder.Entity<Game>()
        //        .HasOne(g => g.Genre)
        //        .WithMany(ge => ge.Games)
        //        .HasForeignKey(g => g.GenreId);
        //}
    }
}
