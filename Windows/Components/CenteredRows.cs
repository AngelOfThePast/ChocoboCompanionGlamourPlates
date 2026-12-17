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
        this.WidestRow = this.widestRowSoFar;
        this.widestRowSoFar = 0;
    }

    public void StartRow(string id)
    {
        this.currentRow = ImGui.GetID(id);
        var rowWidth = this.rowWidths.GetValueOrDefault(this.currentRow, this.WidestRow);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(MathF.Max(0, this.WidestRow - rowWidth) / 2));
        ImGui.BeginGroup();
    }

    public void EndRow()
    {
        ImGui.EndGroup();
        var rowWidth = ImGui.GetItemRectSize().X;
        this.rowWidths[this.currentRow] = rowWidth;
        this.widestRowSoFar = MathF.Max(this.widestRowSoFar, rowWidth);
    }

    #endregion
}
