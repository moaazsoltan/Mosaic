using Android.Views;

namespace Mosaic.App;

/// <summary>Something that slides over a page. While it is open, TalkBack skips the page behind it.</summary>
public abstract class Sheet : Grid
{
	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName != nameof(IsVisible) || Parent is not Grid page) return;

		// Set on Android directly: MAUI's ExcludedWithChildren hides the page but never brings it back.
		foreach (var behind in page.Children.Where(view => view != this))
			if (behind.Handler?.PlatformView is Android.Views.View view)
				view.ImportantForAccessibility = IsVisible ? ImportantForAccessibility.NoHideDescendants : ImportantForAccessibility.Auto;
	}
}

/// <summary>A grid only as tall as its content. When that does not fit, its star row shrinks, so what is in it can scroll.</summary>
public sealed class ShrinkingGrid : Grid
{
	protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
	{
		var natural = base.MeasureOverride(widthConstraint, double.PositiveInfinity);
		return natural.Height <= heightConstraint ? natural : base.MeasureOverride(widthConstraint, heightConstraint);
	}
}
