using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class ScrollArea
{
    #region Fields

    private const float UnscaledMaxHeight = 520;

    private float contentHeight = UnscaledMaxHeight;
    private bool isVisible;

    #endregion

    #region Methods

    public bool Start(float contentWidth)
    {
        var maxHeight = UnscaledMaxHeight * ImGuiHelpers.GlobalScale;
        var height = MathF.Min(contentHeight, maxHeight);
        var width = contentWidth;
        if (contentHeight > maxHeight)
        {
            width += ImGui.GetStyle().ScrollbarSize;
        }

        isVisible = ImGui.BeginChild("list", new Vector2(MathF.Max(1, width), MathF.Max(1, height)));
        return isVisible;
    }

    public void End()
    {
        if (isVisible)
        {
            contentHeight = ImGui.GetCursorPosY();
        }

        ImGui.EndChild();
    }

    #endregion
}
