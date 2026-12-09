using ALKsPersonalUI.Data;
using Bunit;
using Xunit;

namespace ALKsPersonalUI.Tests.Components;

public class LeaderboardTests : BunitContext
{
    private sealed record PlayerScore(string Name, int Score, int Age);

    private static readonly List<Leaderboard<PlayerScore>.Column> DefaultColumns =
    [
        new("Player", item => item.Name),
        new("Score", item => item.Score),
        new("Age", item => item.Age)
    ];

    [Fact]
    public void RendersTopEntriesAndHighlightedEntryOutsideTop()
    {
        var entries = Enumerable.Range(1, 150)
            .Select(i => new PlayerScore($"Player {i}", 10000 - i * 10, 20 + (i % 30)))
            .ToList();
        var newEntry = entries[146]; // 147th entry

        var cut = Render<Leaderboard<PlayerScore>>(parameters => parameters
            .Add(p => p.Items, entries)
            .Add(p => p.Columns, DefaultColumns)
            .Add(p => p.TopCount, 3)
            .Add(p => p.HighlightedItem, newEntry));

        var rows = cut.FindAll("tbody tr");
        // 3 top rows + 1 separator row ("...") + 1 highlighted row (147.) = 5 rows
        Assert.Equal(5, rows.Count);
        Assert.Contains("1.", rows[0].TextContent);
        Assert.Contains("Player 1", rows[0].TextContent);
        Assert.Contains("...", rows[3].TextContent);
        Assert.Contains("147.", rows[4].TextContent);
        Assert.Contains("Player 147", rows[4].TextContent);
        Assert.Contains("leaderboard-row-highlighted", rows[4].ClassName);
    }

    [Fact]
    public void DoesNotRenderSeparatorWhenHighlightedEntryIsInsideTop()
    {
        var entries = new List<PlayerScore>
        {
            new("Alice", 500, 25),
            new("Bob", 400, 30),
            new("Charlie", 300, 22)
        };

        var cut = Render<Leaderboard<PlayerScore>>(parameters => parameters
            .Add(p => p.Items, entries)
            .Add(p => p.Columns, DefaultColumns)
            .Add(p => p.TopCount, 3)
            .Add(p => p.HighlightedItem, entries[1]));

        var rows = cut.FindAll("tbody tr");
        Assert.Equal(3, rows.Count);
        Assert.Empty(cut.FindAll(".leaderboard-separator-row"));
        Assert.Contains("leaderboard-row-highlighted", rows[1].ClassName);
    }

    [Fact]
    public void RendersFallbackHighlightedRowWhenBackendOnlyReturnsTopN()
    {
        var top10 = Enumerable.Range(1, 10)
            .Select(i => new PlayerScore($"Player {i}", 1000 - i * 10, 20))
            .ToList();
        var outsidePlayer = new PlayerScore("E2ETest", 40, 14);

        var cut = Render<Leaderboard<PlayerScore>>(parameters => parameters
            .Add(p => p.Items, top10)
            .Add(p => p.Columns, DefaultColumns)
            .Add(p => p.TopCount, 10)
            .Add(p => p.FallbackHighlightedItem, outsidePlayer)
            .Add(p => p.FallbackHighlightedRank, 12));

        var rows = cut.FindAll("tbody tr");
        // 10 top rows + 1 separator row + 1 fallback highlighted row (12.) = 12 rows
        Assert.Equal(12, rows.Count);
        Assert.Contains("...", rows[10].TextContent);
        Assert.Contains("12.", rows[11].TextContent);
        Assert.Contains("E2ETest", rows[11].TextContent);
        Assert.Contains("40", rows[11].TextContent);
        Assert.Contains("leaderboard-row-highlighted", rows[11].ClassName);
    }

    [Fact]
    public void JsonUiRenderer_Leaderboard_RendersFallback11thRowFromSessionState()
    {
        Services.AddPersonalUILibrary();

        const string json = """
        {
          "id": "lb-fallback",
          "initialState": {
            "sanitizedPlayerName": "E2ETest",
            "playerRank": 12,
            "score": 40
          },
          "initialView": "result",
          "views": {
            "result": {
              "type": "Leaderboard",
              "props": {
                "DataSource": "leaderboard",
                "Columns": "Spiller:name,Point:score",
                "TopCount": "10",
                "HighlightKey": "name",
                "HighlightStateKey": "sanitizedPlayerName",
                "FallbackRankStateKey": "playerRank",
                "FallbackNameStateKey": "sanitizedPlayerName",
                "FallbackScoreStateKey": "score",
                "SeparatorText": "..."
              }
            }
          }
        }
        """;

        var top10 = Enumerable.Range(1, 10)
            .Select(i => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>
            {
                ["name"] = $"Top {i}",
                ["score"] = 1000 - (i * 10)
            })
            .ToList();

        var dataSources = new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, object?>>>
        {
            ["leaderboard"] = top10
        };

        var cut = Render<ALKsPersonalUI.Json.JsonUiRenderer>(p => p
            .Add(x => x.Json, json)
            .Add(x => x.DataSources, dataSources));

        var rows = cut.FindAll("tbody tr");
        Assert.Equal(12, rows.Count);
        Assert.Contains("...", rows[10].TextContent);
        Assert.Contains("12.", rows[11].TextContent);
        Assert.Contains("E2ETest", rows[11].TextContent);
        Assert.Contains("40", rows[11].TextContent);
        Assert.Contains("leaderboard-row-highlighted", rows[11].ClassName);
    }
}

