namespace ALKsPersonalUI.Games;

/// <summary>
/// Represents a short-lived score delta badge (for example, <c>+10</c> or <c>-5</c>)
/// shown near the drop target immediately after a player sorts an item.
/// </summary>
/// <param name="SequenceId">Unique monotonic identifier used as the Blazor <c>@key</c> so consecutive badges animate independently.</param>
/// <param name="PointsDelta">Signed score change applied by the drop (positive for correct, negative for wrong).</param>
/// <param name="XPercent">Horizontal stage anchor percentage (0-100) where the badge appears.</param>
/// <param name="YPercent">Vertical stage anchor percentage (0-100) where the badge appears.</param>
/// <param name="ExpiresAtElapsedSeconds">Elapsed round time in seconds after which the badge is removed.</param>
public sealed record SortingScoreFeedback(
    int SequenceId,
    int PointsDelta,
    double XPercent,
    double YPercent,
    double ExpiresAtElapsedSeconds);
