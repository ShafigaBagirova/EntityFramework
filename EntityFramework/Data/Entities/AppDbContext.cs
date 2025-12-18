using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Data.Entities;

public class AppDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-V6LBTLL\\SQLEXPRESS02;Database=UniveersityDb;Trusted_Connection=True;TrustServerCertificate=True");
    }
    public DbSet<Teacher> Teachers { get; set; }
}
