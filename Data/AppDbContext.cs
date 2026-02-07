using Microsoft.EntityFrameworkCore;

namespace MVC_practice.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Students> Students { get; init; }
        public DbSet<Courses> Courses { get; init; }
        public DbSet<Subjects> Subjects { get; init; }

        public DbSet<Enrollments> Enrollments { get; init; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=IRSH\\SQLEXPRESS;Database=SIMS;Trusted_Connection=True;TrustServerCertificate=True"
            );
            base.OnConfiguring(optionsBuilder);
        }

    }
}
