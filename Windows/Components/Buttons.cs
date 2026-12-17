using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public static class Buttons
{
    public static bool DrawIcon(FontAwesomeIcon icon, string tooltip, bool isEnabled = true)
    {
        ImGui.BeginDisabled(!isEnabled);
        var isClicked = ImGuiComponents.IconButton(icon);
        ImGui.EndDisabled();
        Tooltip.ShowOnHover(tooltip);
        return isClicked;
    }

    public static bool DrawText(string label, string tooltip, bool isEnabled = true, Vector2 size = default)
    {
        ImGui.BeginDisabled(!isEnabled);
        var isClicked = ImGui.Button(label, size);
        ImGui.EndDisabled();
        Tooltip.ShowOnHover(tooltip);
        return isClicked;
    }
}
