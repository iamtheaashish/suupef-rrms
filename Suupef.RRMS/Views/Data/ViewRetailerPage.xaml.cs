
using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Data;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Views.Data;

public partial class ViewRetailerPage : ContentPage
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    private const int PageSize = 10;

    private readonly SemaphoreSlim _loadSemaphore = new(1, 1);
    private CancellationTokenSource? _searchCts;

    private int _skip;
    private bool _hasMore = true;

    private string _searchText = "";
    private string _sortMode = "newest";
    private string? _filterField;
    private string? _filterLetter;

    public ViewRetailerPage(IDbContextFactory<AppDbContext> dbFactory)
    {
        InitializeComponent();
        _dbFactory = dbFactory;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRetailersAsync(true);
    }

    private async void OnCompleteViewClicked(object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is Retailer retailer)
        {
            await Shell.Current.GoToAsync(
                $"{nameof(RetailerDetailsPage)}?retailerId={retailer.Id}");
        }
    }

    private async Task LoadRetailersAsync(bool reset)
    {
        await _loadSemaphore.WaitAsync();

        try
        {
            if (reset)
            {
                _skip = 0;
                _hasMore = true;
                RetailersCollection.ItemsSource = null;
            }

            await using var db = await _dbFactory.CreateDbContextAsync();

            IQueryable<Retailer> query =
                db.Retailers.AsNoTracking();

            // Search across the entire database.
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                string search = _searchText.Trim();

                query = query.Where(r =>
                    r.RetailerName.Contains(search) ||
                    r.ShopName.Contains(search) ||
                    r.Mobile.Contains(search));
            }

            // Alphabetical filters.
            if (_filterField == "retailer" && _filterLetter != null)
            {
                query = query.Where(r =>
                    r.RetailerName.StartsWith(_filterLetter));
            }

            if (_filterField == "shop" && _filterLetter != null)
            {
                query = query.Where(r =>
                    r.ShopName.StartsWith(_filterLetter));
            }

            // Sorting.
            query = _sortMode switch
            {
                "retailer" => query.OrderBy(r => r.RetailerName)
                                   .ThenBy(r => r.Id),

                "shop" => query.OrderBy(r => r.ShopName)
                               .ThenBy(r => r.Id),

                "newest" => query.OrderByDescending(r => r.CreatedAt)
                                 .ThenByDescending(r => r.Id),

                "oldest" => query.OrderBy(r => r.CreatedAt)
                                 .ThenBy(r => r.Id),

                "modified-newest" => query.OrderByDescending(r => r.ModifiedAt)
                                          .ThenByDescending(r => r.Id),

                "modified-oldest" => query.OrderBy(r => r.ModifiedAt)
                                          .ThenBy(r => r.Id),

                _ => query.OrderBy(r => r.Id)
            };

            var records = await query
                .Skip(_skip)
                .Take(PageSize + 1)
                .ToListAsync();

            _hasMore = records.Count > PageSize;

            var page = records.Take(PageSize).ToList();

            var currentItems = RetailersCollection.ItemsSource
                as IList<Retailer>;

            var combined = currentItems?.ToList()
                           ?? new List<Retailer>();

            combined.AddRange(page);

            RetailersCollection.ItemsSource = combined;

            _skip += page.Count;

            LoadMoreButton.IsVisible = _hasMore;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            _loadSemaphore.Release();
        }
    }

    private async void OnSearchTextChanged(
        object? sender,
        TextChangedEventArgs e)
    {
        _searchText = e.NewTextValue ?? "";

        _searchCts?.Cancel();
        _searchCts?.Dispose();

        _searchCts = new CancellationTokenSource();

        try
        {
            await Task.Delay(300, _searchCts.Token);
            await LoadRetailersAsync(true);
        }
        catch (OperationCanceledException)
        {
            // A newer search has replaced this one.
        }
    }

    private async void OnLoadMoreClicked(object? sender, EventArgs e)
    {
        await LoadRetailersAsync(false);
    }

    private async void OnFilterClicked(object? sender, EventArgs e)
    {
        string choice = await DisplayActionSheet(
            "Filter and Sort",
            "Cancel",
            null,
            "Retailer Name (A-Z)",
            "Shop Name (A-Z)",
            "Filter Retailer by Letter",
            "Filter Shop by Letter",
            "ID (Ascending)",
            "Created (Newest First)",
            "Created (Oldest First)",
            "Modified (Newest First)",
            "Modified (Oldest First)",
            "Clear Filters");

        switch (choice)
        {
            case "Retailer Name (A-Z)":
                _sortMode = "retailer";
                break;

            case "Shop Name (A-Z)":
                _sortMode = "shop";
                break;

            case "Filter Retailer by Letter":
                await SelectLetterAsync("retailer");
                return;

            case "Filter Shop by Letter":
                await SelectLetterAsync("shop");
                return;

            case "ID (Ascending)":
                _sortMode = "id";
                break;

            case "Created (Newest First)":
                _sortMode = "newest";
                break;

            case "Created (Oldest First)":
                _sortMode = "oldest";
                break;

            case "Modified (Newest First)":
                _sortMode = "modified-newest";
                break;

            case "Modified (Oldest First)":
                _sortMode = "modified-oldest";
                break;

            case "Clear Filters":
                _sortMode = "newest";
                _filterField = null;
                _filterLetter = null;
                break;

            default:
                return;
        }

        await LoadRetailersAsync(true);
    }

    private async Task SelectLetterAsync(string field)
    {
        string? letter = await DisplayPromptAsync(
            "Alphabetical Filter",
            "Enter one letter (A-Z):",
            "Apply",
            "Cancel",
            maxLength: 1);

        if (string.IsNullOrWhiteSpace(letter))
            return;

        if (letter.Length != 1 || !char.IsLetter(letter[0]))
        {
            await DisplayAlert(
                "Invalid Letter",
                "Enter a single letter.",
                "OK");

            return;
        }

        _filterField = field;
        _filterLetter = letter.ToUpperInvariant();

        await LoadRetailersAsync(true);
    }


    private async void OnCallClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not Retailer retailer)
            return;

        var phone = new string(
            retailer.Mobile.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(phone))
            return;

        await Launcher.Default.OpenAsync($"tel:{phone}");
    }

    private async void OnWhatsAppClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not Retailer retailer)
            return;

        var phone = new string(
            retailer.Mobile.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(phone))
            return;

        var url = $"https://wa.me/{phone}";

        await Launcher.Default.OpenAsync(url);
    }

}
