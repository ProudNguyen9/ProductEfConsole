using Microsoft.EntityFrameworkCore;
using ProductConsoleEF.Models;

namespace ProductConsoleEF.Data;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Category> Category { get; set; }

    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=ProductConsoleEF;Username=postgres;Password=123456");
    }
}