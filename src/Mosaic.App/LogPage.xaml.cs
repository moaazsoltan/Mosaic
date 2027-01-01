using System.Globalization;
using Mosaic.Core;

namespace Mosaic.App;

/// <summary>One log, as a whole year or one month at a time.</summary>
public partial class LogPage : ContentPage, IRefreshable
{
	private readonly ILogStore store;
	private readonly TimeProvider clock;
	private readonly Guid logId;
	private PixelLog log = null!;
	private DateOnly month; // the first day of the month shown
	private bool showYear = true;
	private Guid? highlighted;

	public LogPage(ILogStore store, TimeProvider clock, Guid logId)
	{
		InitializeComponent();
		(this.store, this.clock, this.logId) = (store, clock, logId);
		var today = clock.GetToday();
		month = new DateOnly(today.Year, today.Month, 1);

		Back.Clicked += async (_, _) => await Navigation.PopAsync();
		Edit.Clicked += async (_, _) => await Navigation.PushAsync(new LogEditorPage(store, log));
		Previous.Clicked += (_, _) => Move(-1);
		Next.Clicked += (_, _) => Move(1);
		YearTab.Clicked += (_, _) => Switch(toYear: true);
		MonthTab.Clicked += (_, _) => Switch(toYear: false);
		YearGrid.DayTapped += OpenDay;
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
		log = store.ListLogs().First(saved => saved.Id == logId);
		if (log.Colours.All(colour => colour.Id != highlighted)) highlighted = null;

		var today = clock.GetToday();
		Sheet.SetToday(today);
		var days = store.GetYear(logId, month.Year);
		LogTitle.Text = log.Title;
		Period.Text = showYear ? month.Year.ToString() : month.ToString("MMM yyyy", CultureInfo.InvariantCulture);
		Next.IsEnabled = showYear ? month.Year < today.Year : month.AddMonths(1) <= today;
		Next.Opacity = Next.IsEnabled ? 1 : 0.3;
		YearTab.Style = TabStyle(showYear);
		MonthTab.Style = TabStyle(!showYear);
		YearView.IsVisible = showYear;
		MonthView.IsVisible = !showYear;

		if (showYear) YearGrid.Show(log, days, month.Year, today, highlighted);
		else ShowMonth(days, today);
		ShowKey(showYear ? YearKey : MonthKey);
	}

	private static Style TabStyle(bool selected) =>
		(Style)Application.Current!.Resources[selected ? "MainButton" : "QuietButton"];

	private void Move(int by)
	{
		var today = clock.GetToday();
		month = showYear ? month.AddYears(by) : month.AddMonths(by);
		if (month > today) month = new DateOnly(today.Year, today.Month, 1);
		Refresh();
	}

	private void Switch(bool toYear)
	{
		showYear = toYear;
		Refresh();
	}

	private void OpenDay(DateOnly day) => Sheet.Open(this, store, log, day, clock.GetToday());

	private void ShowMonth(IReadOnlyDictionary<DateOnly, DayEntry> days, DateOnly today)
	{
		MonthGrid.Clear();
		MonthGrid.RowDefinitions = [.. Enumerable.Range(0, 7).Select(_ => new RowDefinition(GridLength.Auto))];
		for (var i = 0; i < 7; i++)
		{
			var label = Ui.Text("MoTuWeThFrSaSu".Substring(i * 2, 2), "SmallQuiet");
			label.HorizontalTextAlignment = TextAlignment.Center;
			MonthGrid.Add(label, i);
		}
		var blanks = MondayCalendar.WeekdayOf(month);
		foreach (var day in MondayCalendar.DaysInMonth(month.Year, month.Month))
		{
			var place = blanks + day.Day - 1;
			MonthGrid.Add(CreateDay(day, days.GetValueOrDefault(day, DayEntry.Empty), today), place % 7, place / 7 + 1);
		}
	}

	private SquareView CreateDay(DateOnly day, DayEntry entry, DateOnly today)
	{
		var shown = highlighted is { } only ? entry with { ColourIds = [.. entry.ColourIds.Where(id => id == only)] } : entry;
		var colours = log.ColoursOn(shown);
		var number = Ui.Text(day.Day.ToString(), day == today ? "HabitName" : "BaseLabel");
		number.HorizontalOptions = LayoutOptions.Center;
		if (colours.Count == 0) number.Themed(Label.TextColorProperty, day == today ? "Ink" : "QuietInk");
		else number.TextColor = colours[colours.Count / 2].GetLuminosity() < 0.5f ? Colors.White : Color.FromArgb("#15284A");

		var cell = new SquareView
		{
			Opacity = day > today ? 0.45 : 1,
			Content = new Grid { Children = { new PixelView { Colours = colours, HasNote = entry.Note.Length > 0, InputTransparent = true }, number } },
		};
		if (day <= today) cell.OnTap(() => OpenDay(day));
		var names = entry.ColourIds.Select(id => log.Colours.First(colour => colour.Id == id).Name);
		SemanticProperties.SetDescription(cell, $"{DayText.FormatLong(day)}, {(entry.ColourIds.Count > 0 ? string.Join(", ", names) : "empty")}");
		return cell;
	}

	/// <summary>What each colour means. Tapping one shows only its days.</summary>
	private void ShowKey(Microsoft.Maui.Controls.Layout host)
	{
		host.Clear();
		foreach (var colour in log.Colours)
		{
			var isOn = highlighted is null || highlighted == colour.Id;
			var name = Ui.Text(colour.Name, "SmallQuiet");
			name.LineBreakMode = LineBreakMode.WordWrap;
			name.MaximumWidthRequest = showYear ? 68 : 200;
			var item = new HorizontalStackLayout
			{
				Spacing = 8,
				MinimumHeightRequest = 44,
				Padding = new Thickness(0, 4, showYear ? 0 : 18, 4),
				Opacity = isOn ? 1 : 0.4,
				Children =
				{
					new PixelView { Colours = [Color.FromArgb(colour.Hex)], WidthRequest = 20, HeightRequest = 20, VerticalOptions = LayoutOptions.Center, InputTransparent = true },
					name,
				},
			}.OnTap(() =>
			{
				highlighted = highlighted == colour.Id ? null : colour.Id;
				Refresh();
			});
			SemanticProperties.SetDescription(item, $"{colour.Name}. Tap to show {(highlighted == colour.Id ? "every colour" : "only this colour")}.");
			host.Add(item);
		}
	}
}
