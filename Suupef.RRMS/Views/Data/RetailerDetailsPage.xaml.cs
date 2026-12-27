using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Data;
using Suupef.RRMS.Data.Models;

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

            await LoadNotesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async Task LoadNotesAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var notes = await db.RetailerNotes
            .AsNoTracking()
            .Where(n => n.RetailerId == _retailerId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        NotesList.Children.Clear();
        NotesCountLabel.Text = $"{notes.Count}/5 Notes";

        foreach (var note in notes)
        {
            var layout = new VerticalStackLayout
            {
                Spacing = 8
            };

            layout.Children.Add(new Label
            {
                Text = note.Heading,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#800000")
            });

            layout.Children.Add(new Label
            {
                Text = note.Content,
                FontSize = 15,
                TextColor = Color.FromArgb("#292929"),
                LineBreakMode = LineBreakMode.WordWrap
            });

            layout.Children.Add(new Label
            {
                Text = $"Created: {note.CreatedAt.ToLocalTime():dd MMM yyyy, hh:mm tt}",
                FontSize = 12,
                TextColor = Color.FromArgb("#888888")
            });

            layout.Children.Add(new Label
            {
                Text = $"Modified: {note.UpdatedAt.ToLocalTime():dd MMM yyyy, hh:mm tt}",
                FontSize = 12,
                TextColor = Color.FromArgb("#888888")
            });

            var buttons = new HorizontalStackLayout
            {
                Spacing = 10
            };

            var editButton = new Button
            {
                Text = "Edit",
                BackgroundColor = Color.FromArgb("#800000"),
                TextColor = Colors.White,
                CornerRadius = 8,
                HeightRequest = 40,
                HorizontalOptions = LayoutOptions.Fill
            };

            editButton.Clicked += async (s, e) =>
                await EditNoteAsync(note.Id);

            var deleteButton = new Button
            {
                Text = "Delete",
                BackgroundColor = Color.FromArgb("#FCE8E6"),
                TextColor = Color.FromArgb("#B3261E"),
                CornerRadius = 8,
                HeightRequest = 40,
                HorizontalOptions = LayoutOptions.Fill
            };

            deleteButton.Clicked += async (s, e) =>
                await DeleteNoteAsync(note.Id);

            buttons.Children.Add(editButton);
            buttons.Children.Add(deleteButton);

            layout.Children.Add(buttons);

            NotesList.Children.Add(new Border
            {
                BackgroundColor = Color.FromArgb("#F7F7F9"),
                Stroke = Color.FromArgb("#E5E5E5"),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                {
                    CornerRadius = 10
                },
                Padding = 12,
                Content = layout
            });
        }
    }

    private async void OnAddNoteClicked(object? sender, EventArgs e)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        int count = await db.RetailerNotes
            .CountAsync(n => n.RetailerId == _retailerId);

        if (count >= 5)
        {
            await DisplayAlert(
                "Limit Reached",
                "A retailer can have maximum 5 notes.",
                "OK");

            return;
        }

        string? heading = await DisplayPromptAsync(
            "Add Note",
            "Enter note heading (maximum 50 characters)",
            maxLength: 50);

        if (string.IsNullOrWhiteSpace(heading))
            return;

        string? content = await DisplayPromptAsync(
            "Add Note",
            "Enter note content (maximum 512 characters)",
            maxLength: 512,
            keyboard: Keyboard.Text);

        if (string.IsNullOrWhiteSpace(content))
            return;

        db.RetailerNotes.Add(new RetailerNote
        {
            RetailerId = _retailerId,
            Heading = heading.Trim(),
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        await LoadNotesAsync();
    }

    private async Task EditNoteAsync(int noteId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var note = await db.RetailerNotes
            .FirstOrDefaultAsync(n => n.Id == noteId);

        if (note == null)
            return;

        string? heading = await DisplayPromptAsync(
            "Edit Note",
            "Enter note heading",
            initialValue: note.Heading,
            maxLength: 50);

        if (heading == null || string.IsNullOrWhiteSpace(heading))
            return;

        string? content = await DisplayPromptAsync(
            "Edit Note",
            "Enter note content",
            initialValue: note.Content,
            maxLength: 512,
            keyboard: Keyboard.Text);

        if (content == null || string.IsNullOrWhiteSpace(content))
            return;

        note.Heading = heading.Trim();
        note.Content = content.Trim();
        note.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        await LoadNotesAsync();
    }

    private async Task DeleteNoteAsync(int noteId)
    {
        bool confirm = await DisplayAlert(
            "Delete Note",
            "Are you sure you want to delete this note?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        await using var db = await _dbFactory.CreateDbContextAsync();

        var note = await db.RetailerNotes
            .FirstOrDefaultAsync(n => n.Id == noteId);

        if (note == null)
            return;

        db.RetailerNotes.Remove(note);
        await db.SaveChangesAsync();

        await LoadNotesAsync();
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