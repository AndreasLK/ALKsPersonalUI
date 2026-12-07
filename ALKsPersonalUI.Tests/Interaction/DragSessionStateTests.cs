using ALKsPersonalUI.Interaction;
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
    public void DropZoneBounds_Contains_MatchesInsideAndRejectsOutside()
    {
        DropZoneBounds bounds = new("bin-1", 50, 80, 10, 10);

        Assert.True(bounds.Contains(50, 80));
        Assert.True(bounds.Contains(60, 90));
        Assert.False(bounds.Contains(61, 80));
        Assert.False(bounds.Contains(50, 69));
    }
}
