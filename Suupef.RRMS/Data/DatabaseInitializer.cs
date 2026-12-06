
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Data;

public static class DatabaseInitializer
{
    private const string SeedKey = "DatabaseResetAndSeed_v1";

    public static async Task InitializeAsync(IServiceProvider services)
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

            const double centerLatitude = 28.728842;
            const double centerLongitude = 77.061620;

            var retailers = Enumerable.Range(0, 20)
                .Select(i =>
                {
                    double angle = i * 2.399963229728653;
                    double radius = 150 + (i % 5) * 150;

                    return new Retailer
                    {
                        RetailerName = names[i],
                        ShopName = shops[i],
                        Mobile = $"9{i + 1:D1}12345678",

                        Latitude = centerLatitude +
                            (radius * Math.Cos(angle)) / 111320.0,

                        Longitude = centerLongitude +
                            (radius * Math.Sin(angle)) /
                            (111320.0 * Math.Cos(centerLatitude * Math.PI / 180)),

                        CreatedAt = DateTime.UtcNow.AddDays(-i * 7),

                        ModifiedAt = i % 3 == 0
                            ? DateTime.UtcNow.AddDays(-i)
                            : null
                    };
                })
                .ToList();

            await db.Set<Retailer>().AddRangeAsync(retailers);
            await db.SaveChangesAsync();

            Preferences.Default.Set(SeedKey, true);
        }
    }
}
