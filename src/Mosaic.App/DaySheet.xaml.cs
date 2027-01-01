using Mosaic.Core;

namespace Mosaic.App;

/// <summary>Slides over a page to colour one day. Colours save on tap, the note when the day is left.</summary>
public partial class DaySheet : Sheet
{
	private Page page = null!;
	private ILogStore store = null!;
	private PixelLog log = null!;
	private DateOnly day, today;
	private DayEntry entry = DayEntry.Empty;

	public DaySheet()
	{
		InitializeComponent();
		Scrim.OnTap(async () => await CloseAsync());
		Done.Clicked += async (_, _) => await CloseAsync();
		Previous.Clicked += async (_, _) => await MoveAsync(-1);
		Next.Clicked += async (_, _) => await MoveAsync(1);
	}

	/// <summary>Something was saved, so the page behind should update.</summary>
	public event Action? Changed;

	public void Open(Page page, ILogStore store, PixelLog log, DateOnly day, DateOnly today)
	{
		(this.page, this.store, this.log, this.today) = (page, store, log, today);
		ShowDay(day);
		IsVisible = true;
	}

	/// <summary>The date changed. An open sheet stays on its day, and keeps a note that is being typed.</summary>
	public void SetToday(DateOnly newToday)
	{
		if (!IsVisible) return;
		today = newToday;
		ShowHeader();
	}

	public async Task CloseAsync()
	{
		if (!await SaveNoteAsync()) return;
		Note.Unfocus();
		IsVisible = false;
	}

	private async Task MoveAsync(int days)
	{
		if (await SaveNoteAsync()) ShowDay(day.AddDays(days));
	}

	private void ShowDay(DateOnly newDay)
	{
		day = newDay;
		entry = store.GetYear(log.Id, day.Year).GetValueOrDefault(day, DayEntry.Empty);
		Note.Text = entry.Note;
		ShowHeader();
		ShowChoices();
	}

	private void ShowHeader()
	{
		DayTitle.Text = day == today ? "Today" : DayText.FormatLong(day);
		LogTitle.Text = day.Year == today.Year ? log.Title : $"{log.Title}, {day.Year}";
		Next.IsEnabled = day < today;
		Next.Opacity = day < today ? 1 : 0.3;
	}

	private void ShowChoices()
	{
		Choices.Clear();
		foreach (var colour in log.Colours) Choices.Add(CreateChoice(colour));
		Hint.Text = entry.IsFull ? "That's the most one day can hold. Tap a colour to take it off."
			: $"Pick up to {DayEntry.MaxColours} colours.";
	}

	private Border CreateChoice(LogColour colour)
	{
		var picked = entry.ColourIds.Contains(colour.Id);
		var swatch = new PixelView { Colours = [Color.FromArgb(colour.Hex)], WidthRequest = 28, HeightRequest = 28, InputTransparent = true };
		var name = Ui.Text(colour.Name, picked ? "HabitName" : "BaseLabel");
		var tick = Ui.Text(picked ? "✓" : "", "HabitName");
		var row = new Grid { ColumnDefinitions = [new(40), new(GridLength.Star), new(GridLength.Auto)], MinimumHeightRequest = 48 };
		row.Add(swatch);
		row.Add(name, 1);
		row.Add(tick, 2);
		var choice = new Border { Style = (Style)Application.Current!.Resources["Card"], Padding = new Thickness(12, 0), Content = row }
			.Themed(BackgroundColorProperty, picked ? "Slot" : "Wall")
			.OnTap(async () => await ToggleAsync(colour));
		SemanticProperties.SetDescription(choice, $"{colour.Name}, {(picked ? "picked" : "not picked")}");
		return choice;
	}

	private async Task ToggleAsync(LogColour colour)
	{
		var changed = entry.Toggle(colour.Id) with { Note = Note.Text ?? "" };
		if (!await SaveAsync(changed)) return;
		ShowChoices();
	}

	private async Task<bool> SaveNoteAsync()
	{
		var note = (Note.Text ?? "").Trim();
		return note == entry.Note || await SaveAsync(entry with { Note = note });
	}

	// Saves first and only then shows it, so the screen never claims something that was not kept.
	private async Task<bool> SaveAsync(DayEntry changed)
	{
		if (!await page.TryAsync(() => store.SaveDay(log.Id, day, changed))) return false;
		entry = changed;
		Changed?.Invoke();
		return true;
	}
}
