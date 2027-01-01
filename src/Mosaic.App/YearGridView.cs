using Mosaic.Core;

namespace Mosaic.App;

/// <summary>A whole year, one pixel per day. Drawn as one picture, because 365 separate views would be slow.</summary>
public sealed class YearGridView : ThemedDrawing
{
	private const string MonthLetters = "JFMAMJJASOND";

	private PixelLog? log;
	private IReadOnlyDictionary<DateOnly, DayEntry> days = new Dictionary<DateOnly, DayEntry>();
	private int year;
	private DateOnly today;
	private Guid? highlighted;

	public YearGridView()
	{
		SemanticProperties.SetDescription(this, "Year grid. The month view reads out each day.");
		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, e) =>
		{
			if (e.GetPosition(this) is { } point && Layout().DayAt(point.X, point.Y, year) is { } day && day <= today)
				DayTapped?.Invoke(day);
		};
		GestureRecognizers.Add(tap);
	}

	public event Action<DateOnly>? DayTapped;

	public void Show(PixelLog log, IReadOnlyDictionary<DateOnly, DayEntry> days, int year, DateOnly today, Guid? highlighted)
	{
		(this.log, this.days, this.year, this.today, this.highlighted) = (log, days, year, today, highlighted);
		Invalidate();
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (width > 0) HeightRequest = Layout().Height;
	}

	private YearGridLayout Layout() => new(Width);

	public override void Draw(ICanvas canvas, RectF box)
	{
		if (log is null) return;
		var layout = new YearGridLayout(box.Width);
		DrawLabels(canvas, layout);
		for (var day = new DateOnly(year, 1, 1); day.Year == year; day = day.AddDays(1))
			DrawDay(canvas, layout, day);
	}

	private void DrawDay(ICanvas canvas, YearGridLayout layout, DateOnly day)
	{
		var (x, y) = layout.PositionOf(day);
		var size = (float)layout.PixelSize;
		var box = new RectF((float)x, (float)y, size, size);
		var entry = days.GetValueOrDefault(day, DayEntry.Empty);
		if (highlighted is { } only) entry = entry with { ColourIds = [.. entry.ColourIds.Where(id => id == only)], Note = "" };

		DrawPixel(canvas, box, log!.ColoursOn(entry), entry.Note.Length > 0, day > today ? 0.45f : 1);
		if (day != today) return;
		canvas.StrokeColor = Ui.Theme("Ink");
		canvas.StrokeSize = 1.5f;
		canvas.DrawRoundedRectangle(box, size * 0.22f);
	}

	private static void DrawLabels(ICanvas canvas, YearGridLayout layout)
	{
		canvas.Font = new Microsoft.Maui.Graphics.Font("Gabarito-Regular.ttf");
		canvas.FontColor = Ui.Theme("QuietInk");
		canvas.FontSize = 11;
		var size = (float)layout.PixelSize;
		for (var month = 1; month <= 12; month++)
		{
			var x = (float)layout.PositionOf(new DateOnly(2000, month, 1)).X;
			canvas.DrawString(MonthLetters[month - 1].ToString(), x, 0, size, 16, HorizontalAlignment.Center, VerticalAlignment.Center);
		}
		for (var day = 1; day <= 31; day++)
		{
			var y = (float)layout.PositionOf(new DateOnly(2000, 1, day)).Y;
			canvas.DrawString(day.ToString(), 0, y, 16, size, HorizontalAlignment.Right, VerticalAlignment.Center);
		}
	}
}
