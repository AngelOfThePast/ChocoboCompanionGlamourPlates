using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;

namespace ChocoboCompanionGlamourPlates;

public static class Buttons
{
    #region Methods

    public static bool DrawIcon(FontAwesomeIcon icon, string tooltip)
    {
        var isClicked = ImGuiComponents.IconButton(icon);
        Tooltip.ShowOnHover(tooltip);
        return isClicked;
    }

    public static void DrawDisabledIcon(FontAwesomeIcon icon, string tooltip)
    {
        ImGui.BeginDisabled();
        ImGuiComponents.IconButton(icon);
        ImGui.EndDisabled();
        Tooltip.ShowOnHover(tooltip);
    }

    public static bool DrawText(string label, string tooltip, Vector2 button_size = default)
    {
        var isClicked = ImGui.Button(label, button_size);
        Tooltip.ShowOnHover(tooltip);
        return isClicked;
    }

    public static void DrawDisabledText(string label, string tooltip, Vector2 button_size = default)
    {
        ImGui.BeginDisabled();
        ImGui.Button(label, button_size);
        ImGui.EndDisabled();
        Tooltip.ShowOnHover(tooltip);
    }

    #endregion
}
