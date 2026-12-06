
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Suupef.RRMS.Data;
using Suupef.RRMS.Views.Data;

namespace Suupef.RRMS;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "suupef_rrms.db");

        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}"));

        builder.Services.AddTransient<AddRetailerPage>();

        var app = builder.Build();

        return app;
    }
}
