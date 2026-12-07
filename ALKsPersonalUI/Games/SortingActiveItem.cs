namespace ALKsPersonalUI.Games;

/// <summary>
/// Represents an active spawned item instance on the <see cref="SortingGame"/> stage.
/// </summary>
public sealed class SortingActiveItem
{
    /// <summary>
    /// Gets the unique instance identifier used for Blazor <c>@key</c> stability.
    /// </summary>
    public string InstanceId { get; }

    /// <summary>
    /// Gets the underlying item definition.
    /// </summary>
    public SortingItemDefinition Definition { get; }

    /// <summary>
    /// Gets or sets the current horizontal position in stage percentage.
    /// </summary>
    public double XPercent { get; set; }

    /// <summary>
    /// Gets or sets the current vertical position in stage percentage.
    /// </summary>
    public double YPercent { get; set; }

    /// <summary>
    /// Gets or sets whether this item has been locked in a target after a wrong placement.
    /// </summary>
    public bool IsLocked { get; set; }

    /// <summary>
    /// Initializes a new <see cref="SortingActiveItem"/>.
    /// </summary>
    public SortingActiveItem(string instanceId, SortingItemDefinition definition, double xPercent, double yPercent)
    {
        InstanceId = instanceId;
        Definition = definition;
        XPercent = xPercent;
        YPercent = yPercent;
    }
}
