using System;
using System.Collections.Generic;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class CenteredRows
{
    private readonly Dictionary<uint, float> rowWidths = new();
    private float widestRow;
    private float widestRowSoFar;

    public float WidestRow => widestRow;

    public void StartFrame()
    {
        widestRow = widestRowSoFar;
        widestRowSoFar = 0;
    }

    // Centers on the widest row, not the window: the window sizes itself to the rows, so using its width makes both jitter.
    public void Draw(string id, Action drawContent)
    {
        var key = ImGui.GetID(id);
        var rowWidth = rowWidths.GetValueOrDefault(key, widestRow);
        var indent = MathF.Floor(MathF.Max(0, widestRow - rowWidth) / 2);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + indent);

        ImGui.BeginGroup();
        drawContent();
        ImGui.EndGroup();

        var drawnWidth = ImGui.GetItemRectSize().X;
        rowWidths[key] = drawnWidth;
        widestRowSoFar = MathF.Max(widestRowSoFar, drawnWidth);
    }
}
