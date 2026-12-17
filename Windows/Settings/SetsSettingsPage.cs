using System;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class SetsSettingsPage(Configuration configuration, BardingCatalog bardingCatalog, IDalamudPluginInterface pluginInterface)
{
    private const int MaxSearchLength = 40;
    private const float FullWidth = -1;

    private string searchText = string.Empty;

    public void Draw()
    {
        ImGui.TextUnformatted("Sort sets");
        DrawSortOption(SetSortOrder.Standard);
        ImGui.SameLine();
        DrawSortOption(SetSortOrder.Alphabetical);

        ImGui.Separator();
        DrawHideDisabledSets();

        ImGui.Separator();
        DrawHideSpecificSets();
    }

    private void DrawSortOption(SetSortOrder sortOrder)
    {
        if (!ImGui.RadioButton(sortOrder.ToString(), configuration.SetSortOrder == sortOrder))
            return;

        configuration.SetSortOrder = sortOrder;
        pluginInterface.SavePluginConfig(configuration);
    }

    private void DrawHideDisabledSets()
    {
        var hideDisabledSets = configuration.HideDisabledSets;
        if (ImGui.Checkbox("Hide disabled sets", ref hideDisabledSets))
        {
            configuration.HideDisabledSets = hideDisabledSets;
            pluginInterface.SavePluginConfig(configuration);
        }
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Hides the greyed out sets that belong to another Grand Company");
    }

    private void DrawHideSpecificSets()
    {
        ImGui.TextUnformatted("Hide specific sets");
        ImGui.SetNextItemWidth(FullWidth);
        ImGui.InputTextWithHint("##search", "Search sets", ref searchText, MaxSearchLength);

        if (ImGui.BeginChild("sets"))
        {
            foreach (var set in bardingCatalog.GetFullSets(configuration.SetSortOrder).Where(Chocobo.OwnsAllPieces).Where(MatchesSearch))
                DrawHideSet(set);
        }
        ImGui.EndChild();
    }

    private bool MatchesSearch(BardingSet set) =>
        set.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase);

    private void DrawHideSet(BardingSet set)
    {
        var isHidden = configuration.HiddenSetIds.Contains(set.Id);
        if (!ImGui.Checkbox($"{set.Name}##{set.Id}", ref isHidden))
            return;

        if (isHidden)
            configuration.HiddenSetIds.Add(set.Id);
        else
            configuration.HiddenSetIds.Remove(set.Id);
        pluginInterface.SavePluginConfig(configuration);
    }
}
