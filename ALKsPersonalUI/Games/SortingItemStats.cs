namespace ALKsPersonalUI.Games;

/// <summary>
/// Tracks correct and wrong placement counts for a single item definition.
/// </summary>
public sealed class SortingItemStats
{
    /// <summary>
    /// Gets the item definition identifier.
    /// </summary>
    public string ItemId { get; }

    /// <summary>
    /// Gets or sets the number of correct placements.
    /// </summary>
    public int Correct { get; set; }

    /// <summary>
    /// Gets or sets the number of wrong placements.
    /// </summary>
    public int Wrong { get; set; }

    /// <summary>
    /// Initializes a new <see cref="SortingItemStats"/>.
    /// </summary>
    public SortingItemStats(string itemId)
    {
        ItemId = itemId;
    }
}
