using ALKsPersonalUI.Interaction;

namespace ALKsPersonalUI.Games;

/// <summary>
/// Defines a spawnable item type and its target mapping in <see cref="SortingGame"/>.
/// </summary>
public sealed record SortingItemDefinition(
    string Id,
    string Name,
    string? Explanation,
    string? Image,
    string TargetId,
    double ScalePercent = InteractionDefaults.DefaultScalePercent,
    double SpawnXPercent = 10.0,
    double SpawnYPercent = 10.0,
    double SpawnWidthPercent = 80.0,
    double SpawnHeightPercent = 40.0,
    int SpawnCount = 1,
    double SpawnIntervalSeconds = 5.0);
