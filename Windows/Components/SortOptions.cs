using System;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public static class SortOptions
{
    #region Methods

    public static TSortOrder Draw<TSortOrder>(string title, TSortOrder current) where TSortOrder : struct, Enum
    {
        var chosen = current;
        ImGui.TextUnformatted(title);
        foreach (var sortOrder in Enum.GetValues<TSortOrder>())
        {
            if (ImGui.RadioButton(sortOrder.ToString(), sortOrder.Equals(current)))
            {
                chosen = sortOrder;
            }

            ImGui.SameLine();
        }

        ImGui.NewLine();
        return chosen;
    }

    #endregion
}
