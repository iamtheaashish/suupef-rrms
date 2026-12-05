using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Data;

public class AppDbContext : DbContext
{
    public DbSet<Retailer> Retailers { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "suup ef_rrms.db");

        optionsBuilder.UseSqlite($"Filename={dbPath}");
    }
}