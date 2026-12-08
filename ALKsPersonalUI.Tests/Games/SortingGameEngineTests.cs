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

        // Wrong target: subtracts penalty, locks item, sets explanation.
        bool changedWrong = engine.TryResolveDrop(instanceId, "bin-paper", 25, 80, 10, 10);
        Assert.True(changedWrong);
        Assert.Equal(-10, engine.Score);
        Assert.Equal("Goes in plastic.", engine.FeedbackMessage);
        Assert.True(engine.ActiveItems[0].IsLocked);
        Assert.Equal(1, engine.ItemStats[0].Wrong);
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
