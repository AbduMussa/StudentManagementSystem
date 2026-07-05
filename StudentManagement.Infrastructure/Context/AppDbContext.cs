using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Models;

namespace StudentManagement.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        // This constructor is needed for MVC Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Keep this for console app / EnsureCreated fallback
        public AppDbContext() { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder options)
        {
            // Only configure if not already configured
            // (MVC configures it via DI, console uses this)
            if (!options.IsConfigured)
            {
                options.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;" +
                    "Database=StudentManagementDb;" +
                    "Trusted_Connection=True;"
                );
            }
        }
    }
}