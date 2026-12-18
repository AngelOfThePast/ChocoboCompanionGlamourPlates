using System;
using System.Collections.Generic;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

// Centers on the widest row, not the window: the window sizes itself to the rows, so using its width makes both jitter.
public sealed class CenteredRows
{
    #region Fields

    private readonly Dictionary<uint, float> RowWidths = new();
    private uint CurrentRow;
    private float WidestRowSoFar;

    #endregion

    #region Properties

    public float WidestRow { get; private set; }

    #endregion

    #region Methods

    public void StartFrame()
    {
        this.WidestRow = this.WidestRowSoFar;
        this.WidestRowSoFar = 0;
    }

    public void StartRow(string line_id)
    {
        this.CurrentRow = ImGui.GetID(line_id);
        var rowWidth = this.RowWidths.GetValueOrDefault(this.CurrentRow, this.WidestRow);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(MathF.Max(0, this.WidestRow - rowWidth) / 2));
        ImGui.BeginGroup();
    }

    public void EndRow()
    {
        ImGui.EndGroup();
        var rowWidth = ImGui.GetItemRectSize().X;
        this.RowWidths[this.CurrentRow] = rowWidth;
        this.WidestRowSoFar = MathF.Max(this.WidestRowSoFar, rowWidth);
    }

    #endregion
}
