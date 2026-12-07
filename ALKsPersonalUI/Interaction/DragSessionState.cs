namespace ALKsPersonalUI.Interaction;

/// <summary>
/// Tracks the active single-pointer drag session inside a <see cref="DragStage"/>.
/// </summary>
public sealed class DragSessionState
{
    /// <summary>
    /// Gets the active pointer identifier, or <c>null</c> when no drag is in progress.
    /// </summary>
    public long? ActivePointerId { get; private set; }

    /// <summary>
    /// Gets the identifier of the item currently being dragged.
    /// </summary>
    public string? ActiveItemId { get; private set; }

    /// <summary>
    /// Gets the current horizontal position in stage percentage.
    /// </summary>
    public double CurrentXPercent { get; private set; }

    /// <summary>
    /// Gets the current vertical position in stage percentage.
    /// </summary>
    public double CurrentYPercent { get; private set; }

    private double _startClientX;
    private double _startClientY;
    private double _originXPercent;
    private double _originYPercent;
    private long _lastMoveTickMs;

    /// <summary>
    /// Attempts to start a new drag session. Extra touches are ignored while a pointer is already active.
    /// </summary>
    /// <param name="pointerId">The pointer identifier from <see cref="Microsoft.AspNetCore.Components.Web.PointerEventArgs"/>.</param>
    /// <param name="itemId">The identifier of the item being grabbed.</param>
    /// <param name="clientX">Initial viewport X coordinate in pixels.</param>
    /// <param name="clientY">Initial viewport Y coordinate in pixels.</param>
    /// <param name="originXPercent">Item's starting X position in stage percentage.</param>
    /// <param name="originYPercent">Item's starting Y position in stage percentage.</param>
    /// <returns><c>true</c> if the drag session started; <c>false</c> if another pointer is already active.</returns>
    public bool TryBeginDrag(
        long pointerId,
        string itemId,
        double clientX,
        double clientY,
        double originXPercent,
        double originYPercent)
    {
        // Ignore secondary touches while a primary pointer already owns the drag.
        if (ActivePointerId.HasValue)
        {
            return false;
        }

        ActivePointerId = pointerId;
        ActiveItemId = itemId;
        _startClientX = clientX;
        _startClientY = clientY;
        _originXPercent = originXPercent;
        _originYPercent = originYPercent;
        CurrentXPercent = originXPercent;
        CurrentYPercent = originYPercent;
        _lastMoveTickMs = 0;
        return true;
    }

    /// <summary>
    /// Updates the dragged item's percentage coordinates if the pointer matches and the throttle window has elapsed.
    /// </summary>
    public bool TryUpdateDrag(long pointerId, double clientX, double clientY, double stageWidthPx, double stageHeightPx)
    {
        if (ActivePointerId != pointerId)
        {
            return false;
        }

        long now = Environment.TickCount64;
        if (now - _lastMoveTickMs < InteractionDefaults.PointerMoveThrottleMs)
        {
            return false;
        }

        _lastMoveTickMs = now;
        double safeWidth = stageWidthPx > 0 ? stageWidthPx : InteractionDefaults.DefaultStageWidthPx;
        double safeHeight = stageHeightPx > 0 ? stageHeightPx : InteractionDefaults.DefaultStageHeightPx;

        double deltaXPercent = ((clientX - _startClientX) / safeWidth) * InteractionDefaults.MaxPercent;
        double deltaYPercent = ((clientY - _startClientY) / safeHeight) * InteractionDefaults.MaxPercent;

        CurrentXPercent = Math.Clamp(_originXPercent + deltaXPercent, InteractionDefaults.MinPercent, InteractionDefaults.MaxPercent);
        CurrentYPercent = Math.Clamp(_originYPercent + deltaYPercent, InteractionDefaults.MinPercent, InteractionDefaults.MaxPercent);
        return true;
    }

    /// <summary>
    /// Ends the active drag session if the pointer matches, returning the final coordinates.
    /// </summary>
    public bool TryEndDrag(long pointerId, out string? itemId, out double xPercent, out double yPercent)
    {
        if (ActivePointerId != pointerId)
        {
            itemId = null;
            xPercent = 0;
            yPercent = 0;
            return false;
        }

        itemId = ActiveItemId;
        xPercent = CurrentXPercent;
        yPercent = CurrentYPercent;
        Clear();
        return true;
    }

    /// <summary>
    /// Resets the drag session state unconditionally.
    /// </summary>
    public void Clear()
    {
        ActivePointerId = null;
        ActiveItemId = null;
        CurrentXPercent = 0;
        CurrentYPercent = 0;
    }
}
