
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Data;

public static class DatabaseInitializer
{
    private const string SeedKey = "DatabaseResetAndSeed_v1";

    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var factory = scope.ServiceProvider
            .GetRequiredService<IDbContextFactory<AppDbContext>>();

        await using var db = await factory.CreateDbContextAsync();

        if (!Preferences.Default.Get(SeedKey, false))
        {
            await db.Database.EnsureDeletedAsync();
        }

        await db.Database.MigrateAsync();

        if (!Preferences.Default.Get(SeedKey, false))
        {

            var names = new[]
            {
    "Amit Sharma", "Rahul Verma", "Priya Gupta", "Neha Singh",
    "Vikas Kumar", "Anjali Yadav", "Rohit Mehta", "Pooja Jain",
    "Karan Malhotra", "Sneha Mishra", "Arjun Das", "Kavita Rao",
    "Manish Tiwari", "Riya Kapoor", "Suresh Patel", "Divya Nair",
    "Deepak Joshi", "Meena Agarwal", "Nitin Saini", "Simran Kaur"
};

            var shops = new[]
            {
    "Sharma General Store", "Verma Kirana", "Gupta Mart",
    "Singh Supermarket", "Kumar Grocery", "Yadav Provision Store",
    "Mehta Departmental Store", "Jain Daily Needs", "Malhotra Traders",
    "Mishra Mini Mart", "Das Fresh Foods", "Rao Grocery",
    "Tiwari Stores", "Kapoor Retail", "Patel General Store",
    "Nair Supermart", "Joshi Kirana", "Agarwal Foods",
    "Saini Daily Needs", "Kaur Provision Store"
};

            var retailers = Enumerable.Range(0, 20)
                .Select(i => new Retailer
                {
                    RetailerName = names[i],
                    ShopName = shops[i],
                    Mobile = $"9{i + 1:D1}12345678",
                    Latitude = 28.50 + (i * 0.013),
                    Longitude = 77.10 + (i * 0.017),
                    CreatedAt = DateTime.UtcNow.AddDays(-i * 7),
                    ModifiedAt = i % 3 == 0
                        ? DateTime.UtcNow.AddDays(-i)
                        : null
                })
                .ToList();

            await db.Set<Retailer>().AddRangeAsync(retailers);
            await db.SaveChangesAsync();


            Preferences.Default.Set(SeedKey, true);
        }
    }
}
