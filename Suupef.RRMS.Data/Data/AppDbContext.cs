
using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Retailer> Retailers => Set<Retailer>();
}
