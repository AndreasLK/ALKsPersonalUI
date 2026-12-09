namespace ALKsPersonalUI.Games;

/// <summary>
/// Default configuration constants for <see cref="SortingGame"/>.
/// </summary>
public static class SortingGameDefaults
{
    /// <summary>
    /// Default round duration in seconds.
    /// </summary>
    public const int DefaultDurationSeconds = 60;

    /// <summary>
    /// Default cutoff window at the end of a round during which no new items spawn.
    /// </summary>
    public const int DefaultNoSpawnSecondsAtEnd = 3;

    /// <summary>
    /// Default points awarded for a correct placement.
    /// </summary>
    public const int DefaultPointsPerCorrect = 10;

    /// <summary>
    /// Default points deducted for an incorrect placement.
    /// </summary>
    public const int DefaultWrongPenaltyPoints = 10;

    /// <summary>
    /// Default simulation tick interval in milliseconds.
    /// </summary>
    public const int SimulationTickMs = 250;

    /// <summary>
    /// Default target hit-zone half-width in stage percentage.
    /// </summary>
    public const double DefaultTargetHalfWidthPercent = 9.0;

    /// <summary>
    /// Default target hit-zone half-height in stage percentage.
    /// </summary>
    public const double DefaultTargetHalfHeightPercent = 12.0;

    /// <summary>
    /// Default state key for the live score.
    /// </summary>
    public const string DefaultScoreStateKey = "score";

    /// <summary>
    /// Default state key for the per-item attempt statistics.
    /// </summary>
    public const string DefaultItemStatsStateKey = "itemThrows";

    /// <summary>
    /// Duration in seconds that a <c>+x</c> / <c>-x</c> score delta badge stays visible after a drop.
    /// </summary>
    public const double ScoreFeedbackDurationSeconds = 1.2;
}
