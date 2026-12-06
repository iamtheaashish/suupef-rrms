
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Devices.Sensors;
using Suupef.RRMS.Data;
using Suupef.RRMS.Models;
using System.Collections.ObjectModel;

namespace Suupef.RRMS.Views.Home;

public partial class NearbyRetailersPage : ContentPage
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public ObservableCollection<Retailer> Retailers { get; } = new();

    private DateTime _lastRefresh = DateTime.MinValue;
    private Location? _lastLocation;
    private bool _isLoading;

    public NearbyRetailersPage(IDbContextFactory<AppDbContext> factory)
    {
        InitializeComponent();

        _factory = factory;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadNearbyRetailersAsync();

        Geolocation.Default.LocationChanged -= OnLocationChanged;
        Geolocation.Default.LocationChanged += OnLocationChanged;

        try
        {
            if (!Geolocation.Default.IsListeningForeground)
            {
                var request = new GeolocationListeningRequest(
                    GeolocationAccuracy.Medium)
                {
                    MinimumTime = TimeSpan.FromSeconds(30)
                };

                await Geolocation.Default.StartListeningForegroundAsync(request);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        Geolocation.Default.LocationChanged -= OnLocationChanged;

        try
        {
            Geolocation.Default.StopListeningForeground();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    private async Task LoadNearbyRetailersAsync(
        Location? currentLocation = null)
    {
        if (_isLoading)
            return;

        try
        {
            _isLoading = true;

            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            RefreshButton.IsEnabled = false;

            currentLocation ??= await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)));

            if (currentLocation == null)
                throw new Exception("Unable to retrieve your location.");

            await using var db = await _factory.CreateDbContextAsync();

            var allRetailers = await db.Set<Retailer>()
                .AsNoTracking()
                .ToListAsync();

            var nearestRetailers = allRetailers
                .Select(r => new
                {
                    Retailer = r,
                    Distance = Location.CalculateDistance(
                        currentLocation,
                        new Location(r.Latitude, r.Longitude),
                        DistanceUnits.Kilometers)
                })
                .OrderBy(x => x.Distance)
                .Take(5)
                .Select(x => x.Retailer)
                .ToList();

            Retailers.Clear();

            foreach (var retailer in nearestRetailers)
                Retailers.Add(retailer);

            _lastLocation = currentLocation;
            _lastRefresh = DateTime.Now;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Location Error", ex.Message, "OK");
        }
        finally
        {
            _isLoading = false;

            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            RefreshButton.IsEnabled = true;
        }
    }

    private async void OnRefreshClicked(object? sender, EventArgs e)
    {
        await LoadNearbyRetailersAsync();
    }

    private void OnLocationChanged(
        object? sender,
        GeolocationLocationChangedEventArgs e)
    {
        if (_isLoading || _lastLocation == null)
            return;

        var distanceInKilometers = Location.CalculateDistance(
            _lastLocation,
            e.Location,
            DistanceUnits.Kilometers);

        if (distanceInKilometers < 0.05)
            return;

        if (DateTime.Now - _lastRefresh < TimeSpan.FromSeconds(30))
            return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await LoadNearbyRetailersAsync(e.Location);
        });
    }

    private async void OnGoToLocationClicked(
        object? sender,
        EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not Retailer retailer)
            return;

        var url =
            $"https://www.google.com/maps/search/?api=1&query={retailer.Latitude},{retailer.Longitude}";

        await Launcher.Default.OpenAsync(url);
    }
}
