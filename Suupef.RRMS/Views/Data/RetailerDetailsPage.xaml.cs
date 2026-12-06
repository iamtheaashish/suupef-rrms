
using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Data;

namespace Suupef.RRMS.Views.Data;

public partial class RetailerDetailsPage : ContentPage, IQueryAttributable
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private int _retailerId;

    private double _latitude;
    private double _longitude;

    public RetailerDetailsPage(IDbContextFactory<AppDbContext> dbFactory)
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
                await DisplayAlert("Not Found", "Retailer record not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            IdLabel.Text = retailer.Id.ToString();
            RetailerNameLabel.Text = retailer.RetailerName;
            ShopNameLabel.Text = retailer.ShopName;
            MobileLabel.Text = retailer.Mobile;

            LatitudeLabel.Text = retailer.Latitude.ToString("F6");
            LongitudeLabel.Text = retailer.Longitude.ToString("F6");

            CreatedAtLabel.Text = retailer.CreatedAt.ToLocalTime()
                .ToString("dd MMM yyyy, hh:mm tt");

            ModifiedAtLabel.Text = retailer.ModifiedAt.HasValue
                ? retailer.ModifiedAt.Value.ToLocalTime()
                    .ToString("dd MMM yyyy, hh:mm tt")
                : "Not modified";

            _latitude = retailer.Latitude;
            _longitude = retailer.Longitude;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnOpenMapClicked(object? sender, EventArgs e)
    {
        string url =
            $"https://www.google.com/maps/search/?api=1&query={_latitude},{_longitude}";

        await Launcher.OpenAsync(url);
    }


private async void OnEditClicked(object? sender, EventArgs e)
{
    await Shell.Current.GoToAsync(
        $"{nameof(EditRetailerPage)}?retailerId={_retailerId}");
}

private async void OnDeleteClicked(object? sender, EventArgs e)
{
    bool confirm = await DisplayAlert(
        "Delete Retailer",
        "Are you sure you want to delete this retailer?",
        "Continue",
        "Cancel");

    if (!confirm)
        return;

    string? password = await DisplayPromptAsync(
        "Confirm Deletion",
        "Enter password to delete.\n\nHint: The password is aashish",
        "Delete",
        "Cancel",
        placeholder: "Enter password",
        maxLength: 20,
        keyboard: Keyboard.Default);

    if (password == null)
        return;

    if (password != "aashish")
    {
        await DisplayAlert(
            "Incorrect Password",
            "The password is incorrect. Retailer was not deleted.",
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
            await Shell.Current.GoToAsync("..");
            return;
        }

        db.Retailers.Remove(retailer);
        await db.SaveChangesAsync();

        await DisplayAlert(
            "Deleted",
            "Retailer deleted successfully.",
            "OK");

        await Shell.Current.GoToAsync("..");
    }
    catch (Exception ex)
    {
        await DisplayAlert("Error", ex.Message, "OK");
    }
}

}
