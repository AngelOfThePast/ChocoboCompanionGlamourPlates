using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public static class Tooltip
{
    #region Methods

    public static void ShowOnHover(string text)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.SetTooltip(text);
        }
    }

    #endregion
}
