using Microsoft.Extensions.DependencyInjection;
using Suupef.RRMS.Views.Shared;
using Suupef.RRMS.Views.Data;
using Suupef.RRMS.Data;

namespace Suupef.RRMS;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		Routing.RegisterRoute(
			nameof(FeatureNotImplementedPage),
			typeof(FeatureNotImplementedPage));

		Routing.RegisterRoute(
			nameof(AddRetailerPage),
			typeof(AddRetailerPage));

		using var db = new AppDbContext();
		db.Database.EnsureCreated();

		
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}