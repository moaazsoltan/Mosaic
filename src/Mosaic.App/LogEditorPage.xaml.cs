using Mosaic.Core;

namespace Mosaic.App;

/// <summary>Adds a log, or changes one.</summary>
public partial class LogEditorPage : ContentPage
{
	private readonly ILogStore store;
	private readonly PixelLog? existing;
	private readonly Guid logId;
	private readonly List<LogColour> colours;

	public LogEditorPage(ILogStore store, PixelLog? existing)
	{
		InitializeComponent();
		(this.store, this.existing) = (store, existing);
		logId = existing?.Id ?? Guid.NewGuid();
		colours = [.. existing?.Colours ?? [NewColour(0)]];

		PageTitle.Text = existing is null ? "New log" : "Edit log";
		LogTitle.MaxLength = PixelLog.MaxTitleLength;
		LogTitle.Text = existing?.Title;
		Save.Text = existing is null ? "Add log" : "Save changes";
		Delete.IsVisible = existing is not null;

		AddColour.Clicked += (_, _) =>
		{
			colours.Add(NewColour(colours.Count));
			ShowColours();
		};
		Cancel.Clicked += async (_, _) => await Navigation.PopAsync();
		Save.Clicked += async (_, _) => await SaveAsync();
		Delete.Clicked += async (_, _) => await DeleteAsync();
		ShowColours();
	}

	protected override bool OnBackButtonPressed()
	{
		if (!Picker.IsVisible) return base.OnBackButtonPressed();
		Picker.IsVisible = false;
		return true;
	}

	private static LogColour NewColour(int index) =>
		new(Guid.NewGuid(), "", ColourPicker.Suggestions[index % ColourPicker.Suggestions.Count]);

	private void ShowColours()
	{
		Colours.Clear();
		for (var i = 0; i < colours.Count; i++) Colours.Add(CreateRow(i));
	}

	private Grid CreateRow(int index)
	{
		var swatch = new PixelView { Colours = [Color.FromArgb(colours[index].Hex)], WidthRequest = 48, HeightRequest = 48 }
			.OnTap(() => Picker.Open(colours[index].Hex, hex =>
			{
				colours[index] = colours[index] with { Hex = hex };
				ShowColours();
			}));
		SemanticProperties.SetDescription(swatch, $"Change colour {index + 1}");

		var name = new Entry { Text = colours[index].Name, Placeholder = "What it means", MaxLength = PixelLog.MaxColourNameLength };
		name.TextChanged += (_, e) => colours[index] = colours[index] with { Name = e.NewTextValue ?? "" };
		var remove = new Button { Text = "×", Style = (Style)Application.Current!.Resources["IconButton"] };
		SemanticProperties.SetDescription(remove, $"Remove colour {index + 1}");
		remove.Clicked += async (_, _) => await RemoveAsync(index);

		var row = new Grid { ColumnDefinitions = [new(48), new(GridLength.Star), new(48)], ColumnSpacing = 8, Children = { swatch } };
		row.Add(new Border { Style = (Style)Application.Current!.Resources["Field"], Content = name }, 1);
		row.Add(remove, 2);
		return row;
	}

	private async Task RemoveAsync(int index)
	{
		var colour = colours[index];
		var wasSaved = existing?.Colours.Any(saved => saved.Id == colour.Id) ?? false;
		if (wasSaved && !await DisplayAlertAsync($"Remove \"{colour.Name}\"?",
				"When you save, it also comes off every day that has it.", "Remove", "Keep")) return;
		colours.Remove(colour);
		ShowColours();
	}

	private async Task SaveAsync()
	{
		var log = new PixelLog(logId, (LogTitle.Text ?? "").Trim(), colours);
		Problem.Text = log.FindProblem() ?? "";
		if (Problem.Text.Length > 0) return;
		if (await this.TryAsync(() => store.Save(log))) await Navigation.PopAsync();
	}

	private async Task DeleteAsync()
	{
		if (!await DisplayAlertAsync($"Delete \"{existing!.Title}\"?",
				"All its days and notes are deleted too. This cannot be undone.", "Delete", "Cancel")) return;
		if (await this.TryAsync(() => store.Delete(logId))) await Navigation.PopToRootAsync();
	}
}
