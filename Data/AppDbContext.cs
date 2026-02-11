using Microsoft.EntityFrameworkCore;

namespace MVC_practice.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Students> Students { get; init; }
    public DbSet<Courses> Courses { get; init; }
    public DbSet<Subjects> Subjects { get; init; }

    public DbSet<Enrollments> Enrollments { get; init; }

    public DbSet<Attendence> Attendence { get; init; }
    public DbSet<Faculty> Faculty { get; init; }

    public DbSet<Fees> Fees { get; init; }
}
