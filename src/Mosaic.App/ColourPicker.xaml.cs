namespace Mosaic.App;

/// <summary>Slides over a page to pick any colour, from a set of ready ones or by mixing.</summary>
public partial class ColourPicker : Sheet
{
	/// <summary>The ready colours. New log colours take them in this order.</summary>
	public static IReadOnlyList<string> Suggestions { get; } =
	[
		"#93C96F", "#4FC4BD", "#6F9BF0", "#F2C34F", "#F39477", "#CF8CC2",
		"#3A7443", "#0B7F86", "#2447A8", "#B87A0A", "#C43D2C", "#7B3A73",
		"#CBE8B4", "#B5E8E2", "#C3D5FA", "#FBE39B", "#FBCDBB", "#EBC8E3",
		"#8E7CC3", "#E66A9A", "#A0785A", "#7F8FA3", "#C7B8EA", "#3B4658",
	];

	// For TalkBack, in the same order.
	private static readonly string[] Names =
	[
		"Green", "Turquoise", "Blue", "Yellow", "Coral", "Pink",
		"Dark green", "Dark turquoise", "Dark blue", "Ochre", "Red", "Plum",
		"Light green", "Light turquoise", "Light blue", "Light yellow", "Peach", "Light pink",
		"Purple", "Bright pink", "Brown", "Grey", "Lavender", "Charcoal",
	];

	private Action<string> picked = _ => { };
	private Color current = Colors.Black;
	private bool isSettingSliders;

	public ColourPicker()
	{
		InitializeComponent();
		Scrim.OnTap(() => IsVisible = false);
		foreach (var slider in new[] { Hue, Strength, Lightness }) slider.ValueChanged += (_, _) => Mix();
		Use.Clicked += (_, _) =>
		{
			IsVisible = false;
			picked(current.ToHex());
		};
		Swatches.RowDefinitions = [.. Enumerable.Range(0, 4).Select(_ => new RowDefinition(GridLength.Auto))];
		for (var i = 0; i < Suggestions.Count; i++)
		{
			var colour = Color.FromArgb(Suggestions[i]);
			var swatch = Ui.PixelButton(new PixelView { Colours = [colour], HeightRequest = 48 }, Names[i], () => Show(colour));
			Swatches.Add(swatch, i % 6, i / 6);
		}
	}

	public void Open(string hex, Action<string> picked)
	{
		this.picked = picked;
		Show(Color.FromArgb(hex));
		IsVisible = true;
	}

	private void Show(Color colour)
	{
		isSettingSliders = true;
		(Hue.Value, Strength.Value, Lightness.Value) = (colour.GetHue(), colour.GetSaturation(), colour.GetLuminosity());
		isSettingSliders = false;
		SetCurrent(colour);
	}

	private void Mix()
	{
		if (!isSettingSliders) SetCurrent(Color.FromHsla(Hue.Value, Strength.Value, Lightness.Value));
	}

	private void SetCurrent(Color colour)
	{
		current = colour;
		Preview.Content = new PixelView { Colours = [colour] };
	}
}
