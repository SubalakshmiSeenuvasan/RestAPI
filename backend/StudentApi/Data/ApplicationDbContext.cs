using Microsoft.EntityFrameworkCore;
using StudentApi.Models;

namespace StudentApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(e =>
        {
            e.Property(s => s.Name).IsRequired().HasMaxLength(100);
            e.Property(s => s.Email).IsRequired().HasMaxLength(254).UseCollation("NOCASE");
            e.Property(s => s.Course).IsRequired().HasMaxLength(100);
            e.HasIndex(s => s.Email).IsUnique();
            e.HasData(
                new Student { Id = 1, Name = "Arun", Email = "arun@example.com", Course = "C#", Age = 22 },
                new Student { Id = 2, Name = "Priya", Email = "pavi@example.com", Course = "Java", Age = 23 },
                new Student { Id = 3, Name = "Kumar", Email = "sankar@example.com", Course = "Python", Age = 21 });
        });
    }
}
