using Mosaic.Core;

namespace Mosaic.App;

/// <summary>Every log, with its last two weeks and today's pixel.</summary>
public partial class HomePage : ContentPage, IRefreshable
{
	private const int DaysShown = 14;

	private readonly ILogStore store;
	private readonly TimeProvider clock;

	public HomePage(ILogStore store, TimeProvider clock)
	{
		InitializeComponent();
		(this.store, this.clock) = (store, clock);
		Add.Clicked += async (_, _) => await Navigation.PushAsync(new LogEditorPage(store, null));
		Sheet.Changed += Refresh;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Refresh();
	}

	protected override bool OnBackButtonPressed()
	{
		if (!Sheet.IsVisible) return base.OnBackButtonPressed();
		_ = Sheet.CloseAsync();
		return true;
	}

	public void Refresh()
	{
		var today = clock.GetToday();
		var logs = store.ListLogs();
		Sheet.SetToday(today);
		DateTitle.Text = DayText.FormatLong(today);
		Empty.IsVisible = logs.Count == 0;
		Logs.Clear();
		foreach (var log in logs) Logs.Add(CreateCard(log, today));
	}

	private Border CreateCard(PixelLog log, DateOnly today)
	{
		var first = today.AddDays(1 - DaysShown);
		var days = store.GetYear(log.Id, today.Year);
		var lastYear = first.Year < today.Year ? store.GetYear(log.Id, first.Year) : days;
		DayEntry EntryOn(DateOnly day) => (day.Year == today.Year ? days : lastYear).GetValueOrDefault(day, DayEntry.Empty);

		var strip = new HorizontalStackLayout { Spacing = 4, InputTransparent = true };
		for (var day = first; day < today; day = day.AddDays(1))
			strip.Add(new PixelView { Colours = log.ColoursOn(EntryOn(day)), WidthRequest = 13, HeightRequest = 13 });

		var entry = EntryOn(today);
		var names = entry.ColourIds.Select(id => log.Colours.First(colour => colour.Id == id).Name);
		var todayText = entry.ColourIds.Count > 0 ? string.Join(", ", names) : "Nothing yet today";
		var text = new VerticalStackLayout
		{
			Spacing = 6,
			Padding = new Thickness(16, 16, 0, 16),
			Children = { Ui.Text(log.Title, "HabitName"), Ui.Text(todayText, "SmallQuiet"), strip },
		}.OnTap(async () => await Navigation.PushAsync(new LogPage(store, clock, log.Id)));
		SemanticProperties.SetDescription(text, $"Open {log.Title}");
		var pixel = Ui.PixelButton(
			new PixelView { Colours = log.ColoursOn(entry), HasNote = entry.Note.Length > 0, WidthRequest = 64, HeightRequest = 64, Margin = new Thickness(0, 16, 16, 16) },
			$"{log.Title}, today, {todayText}{(entry.Note.Length > 0 ? ", has a note" : "")}. Tap to change.",
			() => Sheet.Open(this, store, log, today, today));

		var row = new Grid { ColumnDefinitions = [new(GridLength.Star), new(GridLength.Auto)], ColumnSpacing = 12, Children = { text } };
		row.Add(pixel, 1);
		// The text and the pixel each take taps, so TalkBack can reach both. A tap on the whole card would hide the pixel from it.
		return new Border { Style = (Style)Application.Current!.Resources["Card"], Padding = 0, Content = row };
	}
}
