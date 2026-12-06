
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Data;

namespace Suupef.RRMS.Views.Data;

public partial class EditRetailerPage : ContentPage, IQueryAttributable
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private int _retailerId;

    public EditRetailerPage(IDbContextFactory<AppDbContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("retailerId", out var value))
        {
            _retailerId = Convert.ToInt32(value);
            _ = LoadRetailerAsync();
        }
    }

    private async Task LoadRetailerAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var retailer = await db.Retailers
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == _retailerId);

            if (retailer == null)
            {
                await DisplayAlert("Not Found", "Retailer not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            RetailerNameEntry.Text = retailer.RetailerName;
            ShopNameEntry.Text = retailer.ShopName;
            MobileEntry.Text = retailer.Mobile;

            LatitudeEntry.Text = retailer.Latitude.ToString(
                CultureInfo.InvariantCulture);

            LongitudeEntry.Text = retailer.Longitude.ToString(
                CultureInfo.InvariantCulture);

            LocationStatusLabel.Text = "Existing saved location";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnGetCurrentLocationClicked(
        object? sender, EventArgs e)
    {
        try
        {
            LocationStatusLabel.Text = "Getting current location...";

            var request = new GeolocationRequest(
                GeolocationAccuracy.Medium,
                TimeSpan.FromSeconds(15));

            var location = await Geolocation.Default.GetLocationAsync(request);

            if (location == null)
            {
                LocationStatusLabel.Text = "Unable to determine location.";
                return;
            }

            LatitudeEntry.Text = location.Latitude.ToString(
                CultureInfo.InvariantCulture);

            LongitudeEntry.Text = location.Longitude.ToString(
                CultureInfo.InvariantCulture);

            LocationStatusLabel.Text = "Current location captured successfully.";
        }
        catch (FeatureNotEnabledException)
        {
            LocationStatusLabel.Text = "Please enable GPS on your device.";
        }
        catch (PermissionException)
        {
            LocationStatusLabel.Text = "Location permission was denied.";
        }
        catch (Exception ex)
        {
            LocationStatusLabel.Text = "Location error: " + ex.Message;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string retailerName = RetailerNameEntry.Text?.Trim() ?? "";
        string shopName = ShopNameEntry.Text?.Trim() ?? "";
        string mobile = MobileEntry.Text?.Trim() ?? "";

        if (retailerName.Length < 2 || retailerName.Length > 100 ||
            shopName.Length < 2 || shopName.Length > 150 ||
            !Regex.IsMatch(mobile, @"^[6-9]\d{9}$"))
        {
            await DisplayAlert(
                "Invalid Input",
                "Check retailer name, shop name and mobile number.",
                "OK");
            return;
        }

        if (!double.TryParse(
                LatitudeEntry.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double latitude) ||
            !double.TryParse(
                LongitudeEntry.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double longitude) ||
            latitude < -90 || latitude > 90 ||
            longitude < -180 || longitude > 180)
        {
            await DisplayAlert(
                "Invalid Coordinates",
                "Enter valid latitude and longitude.",
                "OK");
            return;
        }

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var retailer = await db.Retailers
                .FirstOrDefaultAsync(r => r.Id == _retailerId);

            if (retailer == null)
            {
                await DisplayAlert("Not Found", "Retailer not found.", "OK");
                return;
            }

            retailer.RetailerName = retailerName;
            retailer.ShopName = shopName;
            retailer.Mobile = mobile;
            retailer.Latitude = latitude;
            retailer.Longitude = longitude;
            retailer.ModifiedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            await DisplayAlert(
                "Success",
                "Retailer updated successfully.",
                "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
