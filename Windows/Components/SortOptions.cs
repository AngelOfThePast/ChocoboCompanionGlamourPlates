using System;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public static class SortOptions
{
    public static void Draw<TSortOrder>(string title, TSortOrder current, Action<TSortOrder> choose)
        where TSortOrder : struct, Enum
    {
        ImGui.TextUnformatted(title);
        foreach (var sortOrder in Enum.GetValues<TSortOrder>())
        {
            if (ImGui.RadioButton(sortOrder.ToString(), sortOrder.Equals(current)))
                choose(sortOrder);
            ImGui.SameLine();
        }
        ImGui.NewLine();
    }
}
