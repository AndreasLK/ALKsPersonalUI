using System.Text.Json;
using ALKsPersonalUI.Games;
using ALKsPersonalUI.Json;
using Bunit;
using Xunit;

namespace ALKsPersonalUI.Tests.Games;

public sealed class JsonUiSortingNodeRendererTests
{
    [Fact]
    public void JsonUiRenderer_RendersSortingGameFromMinimalJson_WithImageResolverAndDefaults()
    {
        const string json = """
        {
          "type": "SortingGame",
          "props": {
            "DurationSeconds": "60",
            "PointsPerCorrect": "10",
            "WrongPenaltyPoints": "5",
            "NoSpawnSecondsAtEnd": "5",
            "ScoreKey": "score",
            "StatsKey": "itemThrows"
          },
          "data": {
            "targets": [
              {
                "id": "t1",
                "name": "Plast",
                "color": "#2a7",
                "image": "picture.abc.123",
                "xPercent": 20,
                "yPercent": 80
              }
            ],
            "items": [
              {
                "id": "i1",
                "name": "Flaske",
                "targetId": "t1",
                "image": "picture.abc.456",
                "spawnCount": 2
              }
            ]
          },
          "events": {
            "completed": [
              { "type": "Navigate", "target": "result" }
            ]
          }
        }
        """;

        JsonUiNode? node = JsonUiNode.FromJson(json);
        Assert.NotNull(node);
        Assert.True(node.Data.HasValue);

        // Verify record defaults are preserved when optional fields are omitted in JSON.
        JsonElement itemsEl = node.Data.Value.GetProperty("items");
        List<SortingItemDefinition>? items = itemsEl.Deserialize<List<SortingItemDefinition>>(JsonUiDefaults.ReadOptions);
        Assert.NotNull(items);
        Assert.Single(items);
        Assert.Equal(100.0, items[0].ScalePercent);
        Assert.Equal(5.0, items[0].SpawnIntervalSeconds);

        using BunitContext ctx = new();
        IRenderedComponent<JsonUiRenderer> cut = ctx.Render<JsonUiRenderer>(parameters => parameters
            .Add(p => p.Node, node)
            .Add(p => p.ImageResolver, raw => raw.StartsWith("picture.", StringComparison.Ordinal)
                ? $"/api/screen/assets/{raw.Split('.')[^1]}"
                : raw));

        Assert.Contains("Plast", cut.Markup);
        Assert.Contains("/api/screen/assets/123", cut.Markup);
        Assert.True(cut.Instance.TryGetStateValue("score", out object? scoreObj));
        Assert.Equal(0, scoreObj);
        Assert.True(cut.Instance.TryGetStateValue("itemThrows", out object? statsObj));
        Assert.IsAssignableFrom<IReadOnlyList<SortingItemStats>>(statsObj);
    }
}
