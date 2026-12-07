using ALKsPersonalUI.Interaction;

namespace ALKsPersonalUI.Games;

/// <summary>
/// Represents a drop target (e.g., category bin or bucket) in <see cref="SortingGame"/>.
/// </summary>
/// <param name="Id">Unique target identifier.</param>
/// <param name="Name">Display label for the target.</param>
/// <param name="Color">Accent or background color CSS value.</param>
/// <param name="Image">Image URL or asset reference.</param>
/// <param name="XPercent">Horizontal center position in stage percentage.</param>
/// <param name="YPercent">Vertical center position in stage percentage.</param>
/// <param name="ScalePercent">Visual scale percentage (100 = 1.0x).</param>
public sealed record SortingTarget(
    string Id,
    string Name,
    string? Color,
    string? Image,
    double XPercent,
    double YPercent,
    double ScalePercent = InteractionDefaults.DefaultScalePercent);
