using System;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class SearchBox(string hint)
{
    private const int MaxLength = 40;
    private const float UnscaledWidth = 200;
    private const float FullWidth = -1;

    private string text = string.Empty;

    public void Draw()
    {
        ImGui.SetNextItemWidth(UnscaledWidth * ImGuiHelpers.GlobalScale);
        DrawInput();
    }

    public void DrawFullWidth()
    {
        ImGui.SetNextItemWidth(FullWidth);
        DrawInput();
    }

    public void Clear()
    {
        text = string.Empty;
    }

    public bool Matches(Glamour glamour)
    {
        return glamour.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private void DrawInput()
    {
        ImGui.InputTextWithHint("##search", hint, ref text, MaxLength);
    }
}
