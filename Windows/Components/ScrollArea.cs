using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class ScrollArea
{
    #region Fields

    private const float UnscaledMaxHeight = 520;

    private float ContentHeight = UnscaledMaxHeight;
    private bool IsVisible;

    #endregion

    #region Methods

    public bool Start(float content_width)
    {
        var maxHeight = UnscaledMaxHeight * ImGuiHelpers.GlobalScale;
        var width = content_width;
        if (this.ContentHeight > maxHeight)
        {
            width += ImGui.GetStyle().ScrollbarSize;
        }

        this.IsVisible = ImGui.BeginChild("list", new Vector2(MathF.Max(1, width), MathF.Max(1, MathF.Min(this.ContentHeight, maxHeight))));
        return this.IsVisible;
    }

    public void End()
    {
        if (this.IsVisible)
        {
            this.ContentHeight = ImGui.GetCursorPosY();
        }

        ImGui.EndChild();
    }

    #endregion
}
