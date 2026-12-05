using Microsoft.Maui.Devices.Sensors;

namespace Suupef.RRMS.Views.Data;

public partial class AddRetailerPage : ContentPage
{
    private double? _longitude;
    private double? _latitude;

    public AddRetailerPage()
    {
        InitializeComponent();
    }

    private async void OnGetLocationClicked(object? sender, EventArgs e)
    {
        try
        {
            LocationStatusLabel.Text = "Fetching location...";
            LocationButton.IsEnabled = false;

            var request = new GeolocationRequest(
                GeolocationAccuracy.Medium,
                TimeSpan.FromSeconds(10));

            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location == null)
            {
                LocationStatusLabel.Text = "Unable to get location.";
                return;
            }

            _longitude = location.Longitude;
            _latitude = location.Latitude;

            CoordinatesLabel.Text =
                $"Latitude: {_latitude:F6}\nLongitude: {_longitude:F6}";

            LocationStatusLabel.Text = "Location captured successfully.";
        }
        catch (FeatureNotEnabledException)
        {
            LocationStatusLabel.Text = "Please enable device location.";
        }
        catch (PermissionException)
        {
            LocationStatusLabel.Text = "Location permission denied.";
        }
        catch (Exception ex)
        {
            LocationStatusLabel.Text = $"Error: {ex.Message}";
        }
        finally
        {
            LocationButton.IsEnabled = true;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        await DisplayAlert(
            "Information",
            "Database integration is not implemented yet.",
            "OK");
    }
}