using ALKsPersonalUI.Games;
using Xunit;

namespace ALKsPersonalUI.Tests.Games;

public sealed class SortingGameEngineTests
{
    [Fact]
    public void TryResolveDrop_UpdatesScoreAndStats_ForCorrectAndWrongTargets()
    {
        SortingGameEngine engine = new();
        SortingItemDefinition itemDef = new(
            Id: "plastic",
            Name: "Plastic Bottle",
            Explanation: "Goes in plastic.",
            Image: null,
            TargetId: "bin-plastic",
            SpawnCount: 1,
            SpawnIntervalSeconds: 1.0);

        engine.Reset(new[] { itemDef });
        engine.AdvanceTime(1.5, 58.5, 3.0, new[] { itemDef });

        Assert.Single(engine.ActiveItems);
        string instanceId = engine.ActiveItems[0].InstanceId;

        // Wrong target: subtracts penalty, removes item so nothing floats over the bin, sets explanation, and records -10 feedback.
        bool changedWrong = engine.TryResolveDrop(instanceId, "bin-paper", 25, 80, 10, 10);
        Assert.True(changedWrong);
        Assert.Equal(-10, engine.Score);
        Assert.Equal("Goes in plastic.", engine.FeedbackMessage);
        Assert.Empty(engine.ActiveItems);
        Assert.Equal(1, engine.ItemStats[0].Wrong);
        Assert.Single(engine.ScoreFeedbacks);
        Assert.Equal(-10, engine.ScoreFeedbacks[0].PointsDelta);
    }

    [Fact]
    public void TryResolveDrop_RecordsPositiveAndNegativeScoreFeedback_AndExpiresAfterDuration()
    {
        SortingGameEngine engine = new();
        SortingItemDefinition itemDef = new(
            Id: "plastic",
            Name: "Plastic Bottle",
            Explanation: "Goes in plastic.",
            Image: null,
            TargetId: "bin-plastic",
            SpawnCount: 2,
            SpawnIntervalSeconds: 10.0);

        engine.Reset(new[] { itemDef });
        engine.AdvanceTime(0.0, 60.0, 3.0, new[] { itemDef });
        Assert.Equal(2, engine.ActiveItems.Count);

        string firstId = engine.ActiveItems[0].InstanceId;
        string secondId = engine.ActiveItems[1].InstanceId;

        Assert.True(engine.TryResolveDrop(firstId, "bin-plastic", 20, 80, pointsPerCorrect: 15, wrongPenaltyPoints: 5));
        Assert.True(engine.TryResolveDrop(secondId, "bin-metal", 80, 80, pointsPerCorrect: 15, wrongPenaltyPoints: 5));

        Assert.Empty(engine.ActiveItems);
        Assert.Equal(10, engine.Score);
        Assert.Equal(2, engine.ScoreFeedbacks.Count);
        Assert.Equal(15, engine.ScoreFeedbacks[0].PointsDelta);
        Assert.Equal(-5, engine.ScoreFeedbacks[1].PointsDelta);

        // Feedback badges remain visible before the duration expires, then prune cleanly.
        engine.AdvanceTime(0.5, 59.5, 3.0, new[] { itemDef });
        Assert.Equal(2, engine.ScoreFeedbacks.Count);

        engine.AdvanceTime(SortingGameDefaults.ScoreFeedbackDurationSeconds + 0.1, 58.0, 3.0, new[] { itemDef });
        Assert.Empty(engine.ScoreFeedbacks);
    }

    [Fact]
    public void AdvanceTime_SpawnsInitialWaveImmediatelyAtZero_ThenWaitsSpawnInterval()
    {
        SortingGameEngine engine = new();
        SortingItemDefinition itemDef = new(
            Id: "glass",
            Name: "Glass Jar",
            Explanation: "Goes in glass.",
            Image: null,
            TargetId: "bin-glass",
            SpawnCount: 2,
            SpawnIntervalSeconds: 10.0);

        engine.Reset(new[] { itemDef });
        engine.AdvanceTime(0.0, 60.0, 3.0, new[] { itemDef });
        Assert.Equal(2, engine.ActiveItems.Count);

        // Before the 10-second interval elapses, no second wave spawns.
        engine.AdvanceTime(9.9, 50.1, 3.0, new[] { itemDef });
        Assert.Equal(2, engine.ActiveItems.Count);

        // At 10 seconds, the second wave spawns.
        engine.AdvanceTime(10.0, 50.0, 3.0, new[] { itemDef });
        Assert.Equal(4, engine.ActiveItems.Count);
    }
}
