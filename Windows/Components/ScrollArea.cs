using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class ScrollArea
{
    private const float UnscaledMaxHeight = 520;

    private float contentHeight = UnscaledMaxHeight;

    public void Draw(float contentWidth, Action drawContent)
    {
        var maxHeight = UnscaledMaxHeight * ImGuiHelpers.GlobalScale;
        var isScrolling = contentHeight > maxHeight;
        var width = contentWidth + (isScrolling ? ImGui.GetStyle().ScrollbarSize : 0);
        var height = MathF.Min(contentHeight, maxHeight);

        if (ImGui.BeginChild("list", new Vector2(MathF.Max(1, width), MathF.Max(1, height))))
        {
            drawContent();
            contentHeight = ImGui.GetCursorPosY();
        }
        ImGui.EndChild();
    }
}
