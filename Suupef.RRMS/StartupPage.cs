
using Suupef.RRMS.Data;

namespace Suupef.RRMS;

public class StartupPage : ContentPage
{
    public StartupPage()
    {
        Content = new VerticalStackLayout
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                new ActivityIndicator
                {
                    IsRunning = true,
                    IsVisible = true
                },
                new Label
                {
                    Text = "Initializing database...",
                    HorizontalOptions = LayoutOptions.Center
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var services = Application.Current!.Handler!.MauiContext!.Services;

            await DatabaseInitializer.InitializeAsync(services);

            Application.Current.Windows[0].Page = new AppShell();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Database Error",
                ex.Message,
                "OK");
        }
    }
}
