namespace ALKsPersonalUI.Interaction;

/// <summary>
/// Default constants for pointer-based drag-and-drop interactions.
/// </summary>
public static class InteractionDefaults
{
    /// <summary>
    /// Minimum interval in milliseconds between processed pointer-move updates.
    /// </summary>
    public const long PointerMoveThrottleMs = 16;

    /// <summary>
    /// Default percentage scale applied to movable items and drop zones.
    /// </summary>
    public const double DefaultScalePercent = 100.0;

    /// <summary>
    /// Minimum percentage coordinate on either axis.
    /// </summary>
    public const double MinPercent = 0.0;

    /// <summary>
    /// Maximum percentage coordinate on either axis.
    /// </summary>
    public const double MaxPercent = 100.0;

    /// <summary>
    /// Default fallback stage width in pixels when container dimensions are not explicitly supplied.
    /// </summary>
    public const double DefaultStageWidthPx = 1920.0;

    /// <summary>
    /// Default fallback stage height in pixels when container dimensions are not explicitly supplied.
    /// </summary>
    public const double DefaultStageHeightPx = 1080.0;
}
