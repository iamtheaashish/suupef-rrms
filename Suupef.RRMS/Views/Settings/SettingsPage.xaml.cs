using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Storage;
using Suupef.RRMS.Services;

namespace Suupef.RRMS.Views.Settings;

public partial class SettingsPage : ContentPage
{
    private readonly CsvService _csvService;

    public SettingsPage(CsvService csvService)
    {
        InitializeComponent();
        _csvService = csvService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshCountAsync();
    }

    private async Task RefreshCountAsync()
    {
        try
        {
            int count = await _csvService.GetRetailerCountAsync();
            RetailerCountLabel.Text = count.ToString();
        }
        catch (Exception ex)
        {
            RetailerCountLabel.Text = "Unavailable";
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task ShareCsvAsync(string content, string filename)
    {
        string path = Path.Combine(
            FileSystem.CacheDirectory, filename);

        await File.WriteAllTextAsync(
            path, content, new System.Text.UTF8Encoding(true));

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = filename,
            File = new ShareFile(path, "text/csv")
        });
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        try
        {
            string csv = await _csvService.ExportAsync();

            if (string.IsNullOrWhiteSpace(csv))
                return;

            await ShareCsvAsync(
                csv,
                $"Suupef_Retailers_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Export Failed", ex.Message, "OK");
        }
    }

    private async void OnTemplateClicked(object sender, EventArgs e)
    {
        try
        {
            string csv = _csvService.CreateTemplate();

            await ShareCsvAsync(csv, "Suupef_Retailer_Template.csv");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Template Failed", ex.Message, "OK");
        }
    }

    private async void OnImportClicked(object sender, EventArgs e)
    {
        try
        {
            var file = await FilePicker.Default.PickAsync(
                new PickOptions
                {
                    PickerTitle = "Select retailer CSV file",
                    FileTypes = new FilePickerFileType(
                        new Dictionary<DevicePlatform, IEnumerable<string>>
                        {
                            { DevicePlatform.Android, new[] { "text/csv", "text/comma-separated-values", "application/vnd.ms-excel" } }
                        })
                });

            if (file == null)
                return;

            await using var stream = await file.OpenReadAsync();
            using var reader = new StreamReader(stream);

            string csv = await reader.ReadToEndAsync();

            var result = await _csvService.ImportAsync(csv);

            if (result.Errors.Count == 0 &&
                result.Duplicates.Count == 0 &&
                result.ValidRetailers.Count == 0)
            {
                await DisplayAlert("Import", "No records to import.", "OK");
                return;
            }

            string report =
                $"Valid records: {result.ValidRetailers.Count}\n" +
                $"Duplicates: {result.Duplicates.Count}\n" +
                $"Invalid records: {result.Errors.Count}";

            if (result.Duplicates.Count > 0)
            {
                report += "\n\nDUPLICATES:\n" +
                    string.Join("\n", result.Duplicates.Take(15));
            }

            if (result.Errors.Count > 0)
            {
                report += "\n\nERRORS:\n" +
                    string.Join("\n", result.Errors.Take(15));
            }

            await DisplayAlert("Import Report", report, "Continue");

            if (result.ValidRetailers.Count == 0)
                return;

            bool confirm = await DisplayAlert(
                "Confirm Import",
                $"Import {result.ValidRetailers.Count} valid retailers?\n\n" +
                "Existing retailers will not be modified.",
                "Import",
                "Cancel");

            if (!confirm)
                return;

            int imported = await _csvService.SaveImportedAsync(
                result.ValidRetailers);

            await RefreshCountAsync();

            await DisplayAlert(
                "Import Complete",
                $"{imported} retailers imported successfully.",
                "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Import Failed", ex.Message, "OK");
        }
    }

    
private async void OnClearDatabaseClicked(object sender, EventArgs e)
{
    try
    {
        bool confirm = await DisplayAlert(
            "Delete All Records?",
            "This will permanently delete every retailer stored on this device. This action cannot be undone.",
            "Delete Everything",
            "Cancel");

        if (!confirm)
            return;

        bool finalConfirm = await DisplayAlert(
            "Final Confirmation",
            "Are you absolutely sure you want to clear the database?",
            "Yes, Continue",
            "Cancel");

        if (!finalConfirm)
            return;

        string password = await DisplayPromptAsync(
            "Password Required",
            "Enter the password to permanently delete all records.\n\nHint: goluaashish",
            "Confirm",
            "Cancel",
            "Enter password",
            -1,
            Keyboard.Default,
            "");

        if (password != "goluaashish")
        {
            await DisplayAlert(
                "Access Denied",
                "Incorrect password. Database deletion cancelled.",
                "OK");

            return;
        }

        int deleted = await _csvService.ClearDatabaseAsync();

        await RefreshCountAsync();

        await DisplayAlert(
            "Database Cleared",
            $"{deleted} retailer records deleted.",
            "OK");
    }
    catch (Exception ex)
    {
        await DisplayAlert("Error", ex.Message, "OK");
    }
}
}
