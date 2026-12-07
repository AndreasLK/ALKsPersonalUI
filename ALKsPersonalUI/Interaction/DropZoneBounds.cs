namespace ALKsPersonalUI.Interaction;

/// <summary>
/// Represents the percentage-based bounding box of a <see cref="DropZone"/> within a <see cref="DragStage"/>.
/// </summary>
/// <param name="ZoneId">Unique identifier of the drop zone.</param>
/// <param name="CenterXPercent">Horizontal center position as a percentage (0-100).</param>
/// <param name="CenterYPercent">Vertical center position as a percentage (0-100).</param>
/// <param name="HalfWidthPercent">Half-width hit radius as a percentage of stage width.</param>
/// <param name="HalfHeightPercent">Half-height hit radius as a percentage of stage height.</param>
public sealed record DropZoneBounds(
    string ZoneId,
    double CenterXPercent,
    double CenterYPercent,
    double HalfWidthPercent,
    double HalfHeightPercent)
{
    /// <summary>
    /// Determines whether the specified percentage coordinates fall within this drop zone's bounds.
    /// </summary>
    /// <param name="xPercent">Horizontal coordinate in stage percentage.</param>
    /// <param name="yPercent">Vertical coordinate in stage percentage.</param>
    /// <returns><c>true</c> if the point is inside the bounds; otherwise <c>false</c>.</returns>
    public bool Contains(double xPercent, double yPercent)
    {
        bool isWithinX = Math.Abs(xPercent - CenterXPercent) <= HalfWidthPercent;
        bool isWithinY = Math.Abs(yPercent - CenterYPercent) <= HalfHeightPercent;
        return isWithinX && isWithinY;
    }
}
