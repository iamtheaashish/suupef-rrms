
using Microsoft.Extensions.DependencyInjection;
using Suupef.RRMS.Views.Data;

namespace Suupef.RRMS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(AddRetailerPage),
            new RetailerRouteFactory());
    }
}



public class RetailerRouteFactory : RouteFactory
{
    public override Element GetOrCreate()
    {
        var services = Application.Current!
            .Handler!
            .MauiContext!
            .Services;

        return services.GetRequiredService<AddRetailerPage>();
    }

    public override Element GetOrCreate(IServiceProvider services)
    {
        return services.GetRequiredService<AddRetailerPage>();
    }
}


