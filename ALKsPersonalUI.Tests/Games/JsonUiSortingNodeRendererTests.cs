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

    [Fact]
    public void JsonUiRenderer_PreservesScopedThemeOverrides_ThroughKioskShellScaffold()
    {
        const string json = """
        {
          "themePreset": "Default",
          "themeOverrides": {
            "SurfaceBackgroundColor": "#F6FAF1",
            "ActionColor": "#2E8B3E"
          },
          "shell": {
            "type": "KioskShell"
          },
          "initialView": "home",
          "views": {
            "home": {
              "type": "Text",
              "text": "Hello"
            }
          }
        }
        """;

        using BunitContext ctx = new();
        ctx.Services.AddPersonalUILibrary();
        IRenderedComponent<JsonUiRenderer> cut = ctx.Render<JsonUiRenderer>(p => p.Add(x => x.Json, json));

        string scopeStyle = cut.Find(".ui-json-runtime-scope").GetAttribute("style") ?? string.Empty;
        Assert.Contains("--ui-bg-surface: #F6FAF1", scopeStyle);
        Assert.Contains("--ui-action: #2E8B3E", scopeStyle);

        // Inner Scaffold must NOT re-emit global theme variables inline when inside a scoped theme.
        string? scaffoldStyle = cut.Find(".ui-scaffold").GetAttribute("style");
        Assert.True(string.IsNullOrEmpty(scaffoldStyle));
        Assert.NotNull(cut.Find(".ui-json-shell-subtree"));
        Assert.NotNull(cut.Find(".ui-json-view-subtree"));
    }

    [Fact]
    public void JsonUiRenderer_NumberInput_ShowsLabelOnlyWhenExplicitlyProvided()
    {
        const string json = """
        {
          "type": "Column",
          "children": [
            { "type": "NumberInput", "bindKey": "age", "props": { "Label": "Alder" } },
            { "type": "NumberInput", "bindKey": "count" }
          ]
        }
        """;

        using BunitContext ctx = new();
        ctx.Services.AddPersonalUILibrary();
        IRenderedComponent<JsonUiRenderer> cut = ctx.Render<JsonUiRenderer>(p => p.Add(x => x.Node, JsonUiNode.FromJson(json)));

        var labels = cut.FindAll(".number-input-label");
        Assert.Single(labels);
        Assert.Equal("Alder", labels[0].TextContent);
    }

    [Fact]
    public void AspectRatioFrame_EmitsAspectCssVariables_AlongsideAspectRatio()
    {
        using BunitContext ctx = new();
        ctx.Services.AddPersonalUILibrary();
        IRenderedComponent<ALKsPersonalUI.Templates.AspectRatioFrame> cut = ctx.Render<ALKsPersonalUI.Templates.AspectRatioFrame>(p => p
            .Add(x => x.AspectWidth, 16)
            .Add(x => x.AspectHeight, 9));

        string style = cut.Find(".ui-aspect-frame").GetAttribute("style") ?? string.Empty;
        Assert.Contains("--aspect-w: 16", style, StringComparison.Ordinal);
        Assert.Contains("--aspect-h: 9", style, StringComparison.Ordinal);
        Assert.Contains("aspect-ratio: 16 / 9", style, StringComparison.Ordinal);
    }

    [Fact]
    public void SortingGame_RemovesItemAndShowsScorePopup_ForBothCorrectAndWrongDropZones()
    {
        var targets = new[]
        {
            new ALKsPersonalUI.Games.SortingTarget("bin-plastic", "Plast", null, "#2E8B3E", 25, 80),
            new ALKsPersonalUI.Games.SortingTarget("bin-paper", "Papir", null, "#3B82F6", 75, 80)
        };
        var items = new[]
        {
            new ALKsPersonalUI.Games.SortingItemDefinition(
                Id: "bottle",
                Name: "Flaske",
                Explanation: "Skal i plast",
                Image: null,
                TargetId: "bin-plastic",
                SpawnCount: 2,
                SpawnIntervalSeconds: 30.0)
        };

        using BunitContext ctx = new();
        ctx.Services.AddPersonalUILibrary();
        IRenderedComponent<ALKsPersonalUI.Games.SortingGame> cut = ctx.Render<ALKsPersonalUI.Games.SortingGame>(p => p
            .Add(x => x.Targets, targets)
            .Add(x => x.Items, items)
            .Add(x => x.PointsPerCorrect, 10)
            .Add(x => x.WrongPenaltyPoints, 5));

        // Initial wave spawns 2 items immediately at t = 0.
        Assert.Equal(2, cut.FindAll(".ui-movable-item").Count);

        // Drop first item onto the WRONG bin (bin-paper): item is removed and -5 popup appears.
        cut.FindAll(".ui-movable-item")[0].PointerDown(new Microsoft.AspNetCore.Components.Web.PointerEventArgs { PointerId = 1, ClientX = 100, ClientY = 100 });
        cut.Find("[data-zone-id='bin-paper']").PointerUp(new Microsoft.AspNetCore.Components.Web.PointerEventArgs { PointerId = 1 });

        Assert.Single(cut.FindAll(".ui-movable-item"));
        Assert.Contains("-5", cut.Find(".ui-sorting-game__score-popup--negative").TextContent, StringComparison.Ordinal);

        // Drop second item onto the RIGHT bin (bin-plastic): item is removed and +10 popup appears.
        cut.FindAll(".ui-movable-item")[0].PointerDown(new Microsoft.AspNetCore.Components.Web.PointerEventArgs { PointerId = 2, ClientX = 100, ClientY = 100 });
        cut.Find("[data-zone-id='bin-plastic']").PointerUp(new Microsoft.AspNetCore.Components.Web.PointerEventArgs { PointerId = 2 });

        Assert.Empty(cut.FindAll(".ui-movable-item"));
        Assert.Contains("+10", cut.Find(".ui-sorting-game__score-popup--positive").TextContent, StringComparison.Ordinal);
    }
}
