using System;
using System.Collections.Generic;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

// Centers on the widest row, not the window: the window sizes itself to the rows, so using its width makes both jitter.
public sealed class CenteredRows
{
    #region Fields

    private readonly Dictionary<uint, float> rowWidths = new();
    private uint currentRow;
    private float widestRowSoFar;

    #endregion

    #region Properties

    public float WidestRow { get; private set; }

    #endregion

    #region Methods

    public void StartFrame()
    {
        WidestRow = widestRowSoFar;
        widestRowSoFar = 0;
    }

    public void StartRow(string id)
    {
        currentRow = ImGui.GetID(id);
        var rowWidth = rowWidths.GetValueOrDefault(currentRow, WidestRow);
        var emptySpace = MathF.Max(0, WidestRow - rowWidth);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(emptySpace / 2));
        ImGui.BeginGroup();
    }

    public void EndRow()
    {
        ImGui.EndGroup();
        var rowWidth = ImGui.GetItemRectSize().X;
        rowWidths[currentRow] = rowWidth;
        widestRowSoFar = MathF.Max(widestRowSoFar, rowWidth);
    }

    #endregion
}
