namespace ALKsPersonalUI.Games;

/// <summary>
/// Pure C# simulation engine for <see cref="SortingGame"/> managing spawns, scoring, and item statistics.
/// </summary>
public sealed class SortingGameEngine
{
    private readonly Dictionary<string, double> _nextSpawnAtSeconds = new(StringComparer.Ordinal);
    private readonly Dictionary<string, SortingItemStats> _stats = new(StringComparer.Ordinal);
    private readonly List<SortingActiveItem> _activeItems = new();
    private readonly List<SortingScoreFeedback> _scoreFeedbacks = new();
    private readonly Random _random = new();
    private int _nextInstanceNumber;
    private int _nextFeedbackSequence;
    private double _lastElapsedSeconds;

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
    /// Gets the transient <c>+x</c> / <c>-x</c> score delta badges currently visible on the stage.
    /// </summary>
    public IReadOnlyList<SortingScoreFeedback> ScoreFeedbacks => _scoreFeedbacks;

    /// <summary>
    /// Gets the accumulated per-item statistics.
    /// </summary>
    public IReadOnlyList<SortingItemStats> ItemStats => _stats.Values.ToList();

    /// <summary>
    /// Resets the engine for a new round using the provided item definitions.
    /// </summary>
    /// <param name="definitions">Item definitions that will spawn during the round.</param>
    public void Reset(IEnumerable<SortingItemDefinition> definitions)
    {
        Score = 0;
        FeedbackMessage = null;
        _activeItems.Clear();
        _scoreFeedbacks.Clear();
        _nextSpawnAtSeconds.Clear();
        _stats.Clear();
        _nextInstanceNumber = 0;
        _nextFeedbackSequence = 0;
        _lastElapsedSeconds = 0;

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
    /// Advances spawn timers and expires transient score feedback badges based on elapsed round time.
    /// </summary>
    /// <param name="elapsedSeconds">Seconds elapsed since the round began.</param>
    /// <param name="remainingSeconds">Seconds remaining in the round.</param>
    /// <param name="noSpawnSecondsAtEnd">Trailing window in seconds during which no new items spawn.</param>
    /// <param name="definitions">Item definitions eligible to spawn.</param>
    public void AdvanceTime(
        double elapsedSeconds,
        double remainingSeconds,
        double noSpawnSecondsAtEnd,
        IEnumerable<SortingItemDefinition> definitions)
    {
        _lastElapsedSeconds = elapsedSeconds;

        // Prune expired +x/-x score delta badges even during the trailing no-spawn window.
        _scoreFeedbacks.RemoveAll(feedback => elapsedSeconds >= feedback.ExpiresAtElapsedSeconds);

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
    /// <param name="instanceId">Unique runtime identifier of the dropped item instance.</param>
    /// <param name="targetId">Identifier of the <c>DropZone</c> the item was released onto, or <c>null</c> if dropped outside any zone.</param>
    /// <param name="xPercent">Horizontal drop position in stage percentage (0-100).</param>
    /// <param name="yPercent">Vertical drop position in stage percentage (0-100).</param>
    /// <param name="pointsPerCorrect">Points added when <paramref name="targetId"/> matches the item's expected target.</param>
    /// <param name="wrongPenaltyPoints">Points subtracted when <paramref name="targetId"/> does not match the item's expected target.</param>
    /// <returns><c>true</c> if score or statistics changed (item was dropped onto a target); otherwise <c>false</c>.</returns>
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

        // Dropped outside any target: keep the item on the stage where it was released.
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

        // Remove the item on BOTH correct and wrong drops so no orphaned/floating image stays stuck
        // over a bin or blocks future pointer drops onto that bin.
        _activeItems.Remove(item);

        if (string.Equals(item.Definition.TargetId, targetId, StringComparison.Ordinal))
        {
            Score += pointsPerCorrect;
            stat.Correct++;
            FeedbackMessage = null;
            AddScoreFeedback(pointsPerCorrect, xPercent, yPercent);
            return true;
        }

        Score -= wrongPenaltyPoints;
        stat.Wrong++;
        FeedbackMessage = item.Definition.Explanation;
        AddScoreFeedback(-wrongPenaltyPoints, xPercent, yPercent);
        return true;
    }

    /// <summary>
    /// Appends a transient score delta badge at the drop location so the player immediately sees <c>+x</c> or <c>-x</c>.
    /// </summary>
    private void AddScoreFeedback(int pointsDelta, double xPercent, double yPercent)
    {
        _nextFeedbackSequence++;
        _scoreFeedbacks.Add(new SortingScoreFeedback(
            SequenceId: _nextFeedbackSequence,
            PointsDelta: pointsDelta,
            XPercent: xPercent,
            YPercent: yPercent,
            ExpiresAtElapsedSeconds: _lastElapsedSeconds + SortingGameDefaults.ScoreFeedbackDurationSeconds));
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
