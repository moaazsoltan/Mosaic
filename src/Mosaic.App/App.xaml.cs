using Mosaic.Core;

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
		RefreshOnNewDay(window, pages);
		return window;
	}

	private void RefreshOnNewDay(Window window, NavigationPage pages)
	{
		var watcher = new DayWatcher(services.GetRequiredService<TimeProvider>());
		void Check()
		{
			if (watcher.IsNewDay()) (pages.CurrentPage as IRefreshable)?.Refresh();
		}

		// Checking often is simpler than waiting for midnight, and also right when the clock or time zone changes.
		var timer = Dispatcher.CreateTimer();
		timer.Interval = TimeSpan.FromSeconds(10);
		timer.Tick += (_, _) => Check();
		timer.Start();
		window.Stopped += (_, _) => timer.Stop(); // no battery used while the app is hidden
		window.Resumed += (_, _) =>
		{
			Check();
			timer.Start();
		};
	}
}
