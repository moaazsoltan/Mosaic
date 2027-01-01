using Mosaic.Core;

namespace Mosaic.App;

/// <summary>A page that can bring itself up to date, for example on a new day.</summary>
public interface IRefreshable
{
	void Refresh();
}

/// <summary>Small helpers for building screens in code.</summary>
public static class Ui
{
	public static bool IsDark => Application.Current!.RequestedTheme == AppTheme.Dark;

	/// <summary>Whether the phone's text size is set clearly above normal.</summary>
	public static bool HasLargeText => Android.App.Application.Context.Resources?.Configuration?.FontScale > 1.1f;

	/// <summary>A theme colour from Colors.xaml, such as "Slot", for drawing right now.</summary>
	public static Color Theme(string name) => (Color)Application.Current!.Resources[name + (IsDark ? "Dark" : "Light")];

	/// <summary>Sets a theme colour that follows the phone's light or dark setting.</summary>
	public static T Themed<T>(this T view, BindableProperty property, string name) where T : VisualElement
	{
		var resources = Application.Current!.Resources;
		view.SetAppThemeColor(property, (Color)resources[name + "Light"], (Color)resources[name + "Dark"]);
		return view;
	}

	public static T OnTap<T>(this T view, Action action) where T : View
	{
		var tap = new TapGestureRecognizer();
		tap.Tapped += (_, _) => action();
		view.GestureRecognizers.Add(tap);
		return view;
	}

	/// <summary>A pixel that can be tapped. TalkBack finds things by touch but not through a drawing, so an empty label lies on top.</summary>
	public static View PixelButton(PixelView pixel, string description, Action action)
	{
		pixel.InputTransparent = true;
		var button = new Grid { Children = { pixel, new Label() } }.OnTap(action);
		SemanticProperties.SetDescription(button, description);
		return button;
	}

	public static Label Text(string text, string style) =>
		new() { Text = text, Style = (Style)Application.Current!.Resources[style], VerticalOptions = LayoutOptions.Center };

	public static IReadOnlyList<Color> ColoursOn(this PixelLog log, DayEntry entry) =>
		[.. entry.ColourIds.Select(id => log.Colours.First(colour => colour.Id == id)).Select(colour => Color.FromArgb(colour.Hex))];

	/// <summary>Does the work, or tells the person it failed. Returns whether it worked.</summary>
	public static async Task<bool> TryAsync(this Page page, Action work)
	{
		try
		{
			work();
			return true;
		}
		catch (LogStoreException e)
		{
			System.Diagnostics.Debug.WriteLine(e);
			await page.DisplayAlertAsync("Not saved", "This phone could not save the change. Check its free space.", "OK");
			return false;
		}
	}
}
