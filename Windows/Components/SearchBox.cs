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

    public void Draw() => Draw(UnscaledWidth * ImGuiHelpers.GlobalScale);

    public void DrawFullWidth() => Draw(FullWidth);

    public void Clear() => text = string.Empty;

    public bool Matches(BardingSet set) => set.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase);

    private void Draw(float width)
    {
        ImGui.SetNextItemWidth(width);
        ImGui.InputTextWithHint("##search", hint, ref text, MaxLength);
    }
}
