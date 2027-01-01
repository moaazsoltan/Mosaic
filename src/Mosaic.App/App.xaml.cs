namespace Mosaic.App;

public partial class App : Application
{
	private readonly IServiceProvider services;

	public App(IServiceProvider services)
	{
		InitializeComponent();
		this.services = services;
	}

	// Android can ask for a new window while the app is still running, so each one gets its own pages.
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var pages = new NavigationPage(services.GetRequiredService<HomePage>());
		var window = new Window(pages);
		window.Resumed += (_, _) => (pages.CurrentPage as IRefreshable)?.Refresh(); // it may be a new day
		return window;
	}
}
