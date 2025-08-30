using DiaryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DiaryEntry>().HasData(
                 new DiaryEntry
                 {
                     ID = 1,
                     Title = "Went hiking!",
                     Content = "Went hiking with Joe.",
                     Created = new DateTime(2025, 08, 25, 10, 0, 0, DateTimeKind.Utc)
                 },
                 new DiaryEntry
                 {
                     ID = 2,
                     Title = "Movie night",
                     Content = "Watched Inception with friends.",
                     Created = new DateTime(2025, 08, 26, 20, 0, 0, DateTimeKind.Utc)
                 },
                 new DiaryEntry
                 {
                     ID = 3,
                     Title = "Learning EF Core",
                     Content = "Seeded dummy data using HasData().",
                     Created = new DateTime(2025, 08, 27, 8, 30, 0, DateTimeKind.Utc)
                 }
             );
        }
    }
}
