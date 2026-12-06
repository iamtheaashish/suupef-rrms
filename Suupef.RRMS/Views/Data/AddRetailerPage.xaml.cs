
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Devices.Sensors;
using Suupef.RRMS.Data;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Views.Data;

public partial class AddRetailerPage : ContentPage
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    private double? _longitude;
    private double? _latitude;

    public AddRetailerPage(IDbContextFactory<AppDbContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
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
        if (string.IsNullOrWhiteSpace(RetailerNameEntry.Text) ||
            string.IsNullOrWhiteSpace(ShopNameEntry.Text) ||
            string.IsNullOrWhiteSpace(MobileEntry.Text))
        {
            await DisplayAlert("Validation", "Please complete all fields.", "OK");
            return;
        }

        if (_latitude == null || _longitude == null)
        {
            await DisplayAlert("Location Required",
                "Please capture the retailer's GPS location first.", "OK");
            return;
        }

        var retailer = new Retailer
        {
            RetailerName = RetailerNameEntry.Text.Trim(),
            ShopName = ShopNameEntry.Text.Trim(),
            Mobile = MobileEntry.Text.Trim(),
            Latitude = _latitude.Value,
            Longitude = _longitude.Value,
            CreatedAt = DateTime.UtcNow,
            ModifiedAt = null
        };

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            db.Retailers.Add(retailer);
            await db.SaveChangesAsync();

            await DisplayAlert("Success", "Retailer saved successfully.", "OK");
        }
        catch (DbUpdateException ex)
        {
            await DisplayAlert("Database Error", ex.InnerException?.Message ?? ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
