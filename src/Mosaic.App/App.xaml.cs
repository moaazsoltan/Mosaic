namespace Mosaic.App;

public partial class App : Application
{
	private readonly IServiceProvider services;

	public App(IServiceProvider services)
	{
		InitializeComponent();
		this.services = services;
	}

	// Android can ask for a new window while the app is still running, so each one gets its own page.
	protected override Window CreateWindow(IActivationState? activationState) =>
		new(services.GetRequiredService<TodayPage>());
}
