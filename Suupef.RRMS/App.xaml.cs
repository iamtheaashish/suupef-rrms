
using Suupef.RRMS.Views.Shared;

namespace Suupef.RRMS;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(FeatureNotImplementedPage),
            typeof(FeatureNotImplementedPage));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new StartupPage());
    }
}
