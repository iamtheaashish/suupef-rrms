using Suupef.RRMS.Views.Shared;
using Suupef.RRMS.Views.Home;

namespace Suupef.RRMS;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(FeatureNotImplementedPage),
            typeof(FeatureNotImplementedPage));

        Routing.RegisterRoute(
            nameof(NearbyRetailersPage),
            typeof(NearbyRetailersPage));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new StartupPage());
    }
}
