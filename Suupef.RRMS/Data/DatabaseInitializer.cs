using Microsoft.EntityFrameworkCore;

namespace Suupef.RRMS.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var factory = scope.ServiceProvider
            .GetRequiredService<IDbContextFactory<AppDbContext>>();

        await using var db = await factory.CreateDbContextAsync();

        await db.Database.MigrateAsync();
    }
}
