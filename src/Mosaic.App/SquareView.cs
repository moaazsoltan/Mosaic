namespace Mosaic.App;

/// <summary>Takes the width it is given and makes its height match.</summary>
public class SquareView : ContentView
{
	protected override Size MeasureOverride(double widthConstraint, double heightConstraint)
	{
		if (double.IsInfinity(widthConstraint)) return base.MeasureOverride(widthConstraint, heightConstraint);

		// The width includes the margin, which is not part of the square.
		var side = widthConstraint - Margin.HorizontalThickness;
		var height = side + Margin.VerticalThickness;
		base.MeasureOverride(widthConstraint, height);
		return new Size(widthConstraint, height);
	}
}
