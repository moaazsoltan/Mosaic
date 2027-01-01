namespace Mosaic.Core;

/// <summary>One habit on one day, as a tile to show.</summary>
/// <param name="Description">What a screen reader says.</param>
public sealed record DayTile(DateOnly Day, bool IsToday, bool IsPlanned, bool IsDone, string ImageName, string Description);
