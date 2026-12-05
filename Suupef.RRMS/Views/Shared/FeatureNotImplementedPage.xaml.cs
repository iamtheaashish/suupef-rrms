namespace Suupef.RRMS.Views.Shared;

public partial class FeatureNotImplementedPage : ContentPage
{
    public FeatureNotImplementedPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
