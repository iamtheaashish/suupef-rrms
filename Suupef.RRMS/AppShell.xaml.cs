
using Microsoft.Extensions.DependencyInjection;
using Suupef.RRMS.Views.Data;
using Suupef.RRMS.Views.Settings;

namespace Suupef.RRMS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(AddRetailerPage),
            new RetailerRouteFactory<AddRetailerPage>());

        Routing.RegisterRoute(
            nameof(ViewRetailerPage),
            new RetailerRouteFactory<ViewRetailerPage>());

		Routing.RegisterRoute(
			nameof(RetailerDetailsPage),
			new RetailerRouteFactory<RetailerDetailsPage>());

		Routing.RegisterRoute(
			nameof(EditRetailerPage), 
			new RetailerRouteFactory<EditRetailerPage>());
        Routing.RegisterRoute(
            nameof(SettingsPage),
            new RetailerRouteFactory<SettingsPage>());
    }
}

public class RetailerRouteFactory<TPage> : RouteFactory
    where TPage : Page
{
    public override Element GetOrCreate()
    {
        return Application.Current!
            .Handler!
            .MauiContext!
            .Services
            .GetRequiredService<TPage>();
    }

    public override Element GetOrCreate(IServiceProvider services)
    {
        return services.GetRequiredService<TPage>();
    }
}
