namespace ALKsPersonalUI.Games;

/// <summary>
/// Pure C# simulation engine for <see cref="SortingGame"/> managing spawns, scoring, and item statistics.
/// </summary>
public sealed class SortingGameEngine
{
    private readonly Dictionary<string, double> _nextSpawnAtSeconds = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SortingItemStats> _stats = new(StringComparer.Ordinal);
    private readonly List<SortingActiveItem> _activeItems = new();
    private readonly Random _random = new();
    private int _nextInstanceNumber;

    /// <summary>
    /// Gets the current score (may be negative).
    /// </summary>
    public int Score { get; private set; }

    /// <summary>
    /// Gets the latest feedback message (e.g., explanation on a wrong placement).
    /// </summary>
    public string? FeedbackMessage { get; private set; }

    /// <summary>
    /// Gets the currently active items on the stage.
    /// </summary>
    public IReadOnlyList<SortingActiveItem> ActiveItems => _activeItems;

    /// <summary>
    /// Gets the accumulated per-item statistics.
    /// </summary>
    public IReadOnlyList<SortingItemStats> ItemStats => _stats.Values.ToList();

    /// <summary>
    /// Resets the engine for a new round using the provided item definitions.
    /// </summary>
    public void Reset(IEnumerable<SortingItemDefinition> definitions)
    {
        Score = 0;
        FeedbackMessage = null;
        _activeItems.Clear();
        _nextSpawnAtSeconds.Clear();
        _stats.Clear();
        _nextInstanceNumber = 0;

        foreach (SortingItemDefinition def in definitions)
        {
            if (string.IsNullOrWhiteSpace(def.Id))
            {
                continue;
            }

            _stats[def.Id] = new SortingItemStats(def.Id);
            // Schedule the initial wave immediately at t = 0 so the stage is never empty at round start.
            _nextSpawnAtSeconds[def.Id] = 0.0;
        }
    }

    /// <summary>
    /// Advances spawn timers based on elapsed round time and spawns due items.
    /// </summary>
    public void AdvanceTime(
        double elapsedSeconds,
        double remainingSeconds,
        double noSpawnSecondsAtEnd,
        IEnumerable<SortingItemDefinition> definitions)
    {
        if (remainingSeconds <= noSpawnSecondsAtEnd)
        {
            return;
        }

        foreach (SortingItemDefinition def in definitions)
        {
            if (string.IsNullOrWhiteSpace(def.Id) || !_nextSpawnAtSeconds.TryGetValue(def.Id, out double nextAt))
            {
                continue;
            }

            if (elapsedSeconds < nextAt)
            {
                continue;
            }

            SpawnBatch(def);
            double interval = def.SpawnIntervalSeconds > 0 ? def.SpawnIntervalSeconds : 5.0;
            _nextSpawnAtSeconds[def.Id] = nextAt + interval;
        }
    }

    /// <summary>
    /// Handles an item being dropped at the given coordinates and optional target zone.
    /// </summary>
    public bool TryResolveDrop(
        string instanceId,
        string? targetId,
        double xPercent,
        double yPercent,
        int pointsPerCorrect,
        int wrongPenaltyPoints)
    {
        SortingActiveItem? item = _activeItems.FirstOrDefault(i => string.Equals(i.InstanceId, instanceId, StringComparison.Ordinal));
        if (item is null || item.IsLocked)
        {
            return false;
        }

        // Dropped outside any target: keep the item where it was released.
        if (string.IsNullOrEmpty(targetId))
        {
            item.XPercent = xPercent;
            item.YPercent = yPercent;
            return false;
        }

        if (!_stats.TryGetValue(item.Definition.Id, out SortingItemStats? stat))
        {
            stat = new SortingItemStats(item.Definition.Id);
            _stats[item.Definition.Id] = stat;
        }

        if (string.Equals(item.Definition.TargetId, targetId, StringComparison.Ordinal))
        {
            Score += pointsPerCorrect;
            stat.Correct++;
            FeedbackMessage = null;
            _activeItems.Remove(item);
            return true;
        }

        Score -= wrongPenaltyPoints;
        stat.Wrong++;
        FeedbackMessage = item.Definition.Explanation;
        item.XPercent = xPercent;
        item.YPercent = yPercent;
        item.IsLocked = true;
        return true;
    }

    private void SpawnBatch(SortingItemDefinition def)
    {
        int count = Math.Max(1, def.SpawnCount);
        for (int i = 0; i < count; i++)
        {
            _nextInstanceNumber++;
            double x = def.SpawnXPercent + (_random.NextDouble() * def.SpawnWidthPercent);
            double y = def.SpawnYPercent + (_random.NextDouble() * def.SpawnHeightPercent);
            string instanceId = $"{def.Id}_{_nextInstanceNumber}";
            _activeItems.Add(new SortingActiveItem(instanceId, def, x, y));
        }
    }
}
