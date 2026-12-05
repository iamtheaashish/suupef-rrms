using Suupef.RRMS.Views.Shared;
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


	private async void OnFeatureClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(
			nameof(FeatureNotImplementedPage));
	}

}
