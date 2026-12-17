using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class SearchBox(string hint)
{
    #region Fields

    private const int MaxLength = 40;
    private const float UnscaledWidth = 200;
    private const float FullWidth = -1;

    private string Text = string.Empty;

    #endregion

    #region Methods

    public void Draw()
    {
        ImGui.SetNextItemWidth(UnscaledWidth * ImGuiHelpers.GlobalScale);
        this.DrawInput();
    }

    public void DrawFullWidth()
    {
        ImGui.SetNextItemWidth(FullWidth);
        this.DrawInput();
    }

    public void Clear()
    {
        this.Text = string.Empty;
    }

    public bool Matches(Glamour glamour)
    {
        return glamour.Name.Contains(this.Text.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void DrawInput()
    {
        ImGui.InputTextWithHint("##search", hint, ref this.Text, MaxLength);
    }

    #endregion
}
