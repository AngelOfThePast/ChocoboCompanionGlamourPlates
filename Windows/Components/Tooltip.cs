using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public static class Tooltip
{
    #region Methods

    public static void ShowOnHover(string tooltip_text)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.SetTooltip(tooltip_text);
        }
    }

    #endregion
}
