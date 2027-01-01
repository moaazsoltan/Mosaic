namespace Mosaic.App;

/// <summary>A drawing that repaints when the phone switches between light and dark.</summary>
public abstract class ThemedDrawing : GraphicsView, IDrawable
{
	protected ThemedDrawing()
	{
		Drawable = this;
		BackgroundColor = Colors.Transparent;
		Loaded += (_, _) => Application.Current!.RequestedThemeChanged += Repaint;
		Unloaded += (_, _) => Application.Current!.RequestedThemeChanged -= Repaint;
	}

	private void Repaint(object? sender, AppThemeChangedEventArgs e) => Invalidate();

	public abstract void Draw(ICanvas canvas, RectF dirtyRect);

	/// <summary>One day: its colours side by side, or an empty slot.</summary>
	protected static void DrawPixel(ICanvas canvas, RectF box, IReadOnlyList<Color> colours, bool hasNote, float opacity = 1)
	{
		var radius = box.Width * 0.22f;
		canvas.SaveState();
		canvas.Alpha = opacity;
		canvas.FillColor = colours.Count > 0 ? colours[0] : Ui.Theme("Slot");
		canvas.FillRoundedRectangle(box, radius);
		if (colours.Count > 1)
		{
			var shape = new PathF();
			shape.AppendRoundedRectangle(box, radius);
			canvas.ClipPath(shape);
			var stripe = box.Width / colours.Count;
			for (var i = 1; i < colours.Count; i++)
			{
				canvas.FillColor = colours[i];
				canvas.FillRectangle(box.X + i * stripe, box.Y, stripe + 1, box.Height);
			}
		}
		if (hasNote)
		{
			canvas.FillColor = colours.Count > 0 ? Color.FromArgb("#15284A") : Ui.Theme("QuietInk");
			var dot = Math.Max(1.6f, box.Width * 0.07f);
			canvas.FillCircle(box.Right - dot * 2.2f, box.Y + dot * 2.2f, dot);
		}
		canvas.RestoreState();
	}
}

/// <summary>One day's pixel.</summary>
public sealed class PixelView : ThemedDrawing
{
	public IReadOnlyList<Color> Colours { get; init; } = [];

	public bool HasNote { get; init; }

	public override void Draw(ICanvas canvas, RectF box) => DrawPixel(canvas, box, Colours, HasNote);
}
