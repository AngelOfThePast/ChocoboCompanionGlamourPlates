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

    public bool Start(float content_width)
    {
        var maxHeight = UnscaledMaxHeight * ImGuiHelpers.GlobalScale;
        var width = content_width;
        if (this.contentHeight > maxHeight)
        {
            width += ImGui.GetStyle().ScrollbarSize;
        }

        this.isVisible = ImGui.BeginChild("list", new Vector2(MathF.Max(1, width), MathF.Max(1, MathF.Min(this.contentHeight, maxHeight))));
        return this.isVisible;
    }

    public void End()
    {
        if (this.isVisible)
        {
            this.contentHeight = ImGui.GetCursorPosY();
        }

        ImGui.EndChild();
    }

    #endregion
}
