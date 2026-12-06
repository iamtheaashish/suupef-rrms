
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Suupef.RRMS.Data;

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>();

        options.UseSqlite(
            $"Filename={Path.Combine(Path.GetTempPath(), "supef_design.db")}");

        return new AppDbContext(options.Options);
    }
}
