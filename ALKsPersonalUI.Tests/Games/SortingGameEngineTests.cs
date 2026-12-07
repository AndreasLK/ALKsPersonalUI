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
}
