
using Suupef.RRMS.Views.Shared;
using Suupef.RRMS.Views.Data;
using Suupef.RRMS.Views.Home;
using Suupef.RRMS.Views.Settings;

namespace Suupef.RRMS;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnWebsiteTapped(object? sender, TappedEventArgs e)
    {
        await Launcher.OpenAsync("https://aashishraj.me/");
    }

    private async void OnSourceCodeTapped(object sender, TappedEventArgs e)
    {
        await Launcher.OpenAsync("https://github.com/iamtheaashish/suupef-rrms");
    }

    private async void OnLicenseTapped(object sender, TappedEventArgs e)
    {
        await Launcher.OpenAsync("https://github.com/iamtheaashish/suupef-rrms/blob/main/LICENSE");
    }

    private async void OnFeatureClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FeatureNotImplementedPage));
    }

    private async void OnAddDataClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddRetailerPage));
    }

    private async void OnViewDataClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ViewRetailerPage));
    }

    private async void OnViewNearbyClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NearbyRetailersPage));
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}
