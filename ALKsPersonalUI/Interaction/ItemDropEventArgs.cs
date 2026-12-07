namespace ALKsPersonalUI.Interaction;

/// <summary>
/// Event arguments raised when a <see cref="MovableItem"/> is released on a <see cref="DragStage"/>.
/// </summary>
/// <param name="ItemId">Identifier of the moved item.</param>
/// <param name="ZoneId">Identifier of the matched <see cref="DropZone"/>, or <c>null</c> if dropped outside any zone.</param>
/// <param name="XPercent">Final horizontal position in stage percentage.</param>
/// <param name="YPercent">Final vertical position in stage percentage.</param>
public sealed record ItemDropEventArgs(
    string ItemId,
    string? ZoneId,
    double XPercent,
    double YPercent);
