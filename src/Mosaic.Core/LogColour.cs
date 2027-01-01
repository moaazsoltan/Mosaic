namespace Mosaic.Core;

/// <summary>A colour with a meaning, such as "slept well".</summary>
/// <param name="Hex">Like #6F9BF0.</param>
public sealed record LogColour(Guid Id, string Name, string Hex);
