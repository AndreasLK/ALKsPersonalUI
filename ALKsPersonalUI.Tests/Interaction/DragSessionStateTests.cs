using ALKsPersonalUI.Interaction;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace ALKsPersonalUI.Tests.Interaction;

public sealed class DragSessionStateTests
{
    [Fact]
    public void TryBeginDrag_IgnoresSecondaryPointer_WhenPrimaryIsActive()
    {
        DragSessionState state = new();

        bool first = state.TryBeginDrag(1, "item-a", 100, 100, 20, 30);
        bool second = state.TryBeginDrag(2, "item-b", 200, 200, 50, 60);

        Assert.True(first);
        Assert.False(second);
        Assert.Equal(1, state.ActivePointerId);
        Assert.Equal("item-a", state.ActiveItemId);
    }

    [Fact]
    public void TryUpdateDrag_RecordsRawPixelDeltas_IndependentOfReferenceStageSize()
    {
        DragSessionState state = new();

        Assert.True(state.TryBeginDrag(1, "item-a", 500, 300, 25, 40));
        Assert.True(state.TryUpdateDrag(1, 642, 255, 1280, 720));

        Assert.Equal(25, state.OriginXPercent);
        Assert.Equal(40, state.OriginYPercent);
        Assert.Equal(142, state.DeltaXPx);
        Assert.Equal(-45, state.DeltaYPx);
    }

    [Fact]
    public void HoveredZone_TracksActiveZone_AndIgnoresStaleZoneClears()
    {
        DragSessionState state = new();
        state.TryBeginDrag(1, "item-a", 100, 100, 20, 30);

        Assert.True(state.TrySetHoveredZone(1, "bin-a"));
        Assert.Equal("bin-a", state.HoveredZoneId);

        Assert.True(state.TrySetHoveredZone(1, "bin-b"));
        Assert.False(state.TryClearHoveredZone(1, "bin-a"));
        Assert.Equal("bin-b", state.HoveredZoneId);

        Assert.True(state.TryClearHoveredZone(1, "bin-b"));
        Assert.Null(state.HoveredZoneId);
    }

    [Fact]
    public void DragStage_UsesPixelCalcOffsetWhileDragging_AndResolvesDropViaDropZonePointerUp()
    {
        ItemDropEventArgs? dropped = null;

        using BunitContext ctx = new();
        IRenderedComponent<DragStage> cut = ctx.Render<DragStage>(p => p
            .Add(x => x.ReferenceWidthPx, 1280)
            .Add(x => x.ReferenceHeightPx, 720)
            .Add(x => x.OnItemDropped, EventCallback.Factory.Create<ItemDropEventArgs>(this, args => dropped = args))
            .AddChildContent(builder =>
            {
                builder.OpenComponent<DropZone>(0);
                builder.AddAttribute(1, nameof(DropZone.ZoneId), "bin-plastic");
                builder.AddAttribute(2, nameof(DropZone.XPercent), 80.0);
                builder.AddAttribute(3, nameof(DropZone.YPercent), 75.0);
                builder.CloseComponent();

                builder.OpenComponent<MovableItem>(4);
                builder.AddAttribute(5, nameof(MovableItem.ItemId), "bottle-1");
                builder.AddAttribute(6, nameof(MovableItem.XPercent), 20.0);
                builder.AddAttribute(7, nameof(MovableItem.YPercent), 30.0);
                builder.CloseComponent();
            }));

        cut.Find(".ui-movable-item").PointerDown(new PointerEventArgs { PointerId = 1, ClientX = 100, ClientY = 100 });
        cut.Find(".ui-drag-stage").PointerMove(new PointerEventArgs { PointerId = 1, ClientX = 350, ClientY = 220 });

        string draggingStyle = cut.Find(".ui-movable-item").GetAttribute("style") ?? string.Empty;
        Assert.Contains("left: calc(20% + 250px);", draggingStyle, StringComparison.Ordinal);
        Assert.Contains("top: calc(30% + 120px);", draggingStyle, StringComparison.Ordinal);

        // Even though the reference-width percentage wouldn't reach 80%, DropZone's pointerup resolves the drop accurately.
        cut.Find(".ui-drop-zone").PointerEnter(new PointerEventArgs { PointerId = 1 });
        Assert.Contains("ui-drop-zone--active", cut.Find(".ui-drop-zone").ClassList);
        cut.Find(".ui-drop-zone").PointerUp(new PointerEventArgs { PointerId = 1 });

        Assert.NotNull(dropped);
        Assert.Equal("bottle-1", dropped.ItemId);
        Assert.Equal("bin-plastic", dropped.ZoneId);
        Assert.Equal(80.0, dropped.XPercent);
        Assert.Equal(75.0, dropped.YPercent);
    }

    [Fact]
    public void DropZoneBounds_Contains_MatchesInsideAndRejectsOutside()
    {
        DropZoneBounds bounds = new("bin-1", 50, 80, 10, 10);

        Assert.True(bounds.Contains(50, 80));
        Assert.True(bounds.Contains(60, 90));
        Assert.False(bounds.Contains(61, 80));
        Assert.False(bounds.Contains(50, 69));
    }
}
