using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public static class Tooltip
{
    public static void ShowOnHover(string text)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.SetTooltip(text);
        }
    }
}
