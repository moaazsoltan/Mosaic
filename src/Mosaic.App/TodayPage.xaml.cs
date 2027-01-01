using Mosaic.Core;

namespace Mosaic.App;

public partial class TodayPage : ContentPage
{
	private readonly IHabitStore store;
	private readonly TimeProvider clock;

	public TodayPage(IHabitStore store, TimeProvider clock)
	{
		InitializeComponent();
		this.store = store;
		this.clock = clock;
		Refresh();
	}

	private void Refresh() =>
		BindingContext = new TodayScreen(store, DateOnly.FromDateTime(clock.GetLocalNow().DateTime));
}
