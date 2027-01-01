using Mosaic.Core;

namespace Mosaic.App;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		for (var i = 0; i < 6; i++)
		{
			Tiles.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Tiles.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		}
		for (var pattern = 0; pattern < 6; pattern++)
			for (var colour = 0; colour < 6; colour++)
				Tiles.Add(new Image { Source = new TileStyle(colour, pattern).ImageName + ".png" }, colour, pattern);
	}
}
