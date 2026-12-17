using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class SetsSettingsPage(Configuration configuration, BardingCatalog bardingCatalog) : SettingsPage
{
    private readonly SearchBox searchBox = new("Search sets");

    public override string Title => "Sets";

    public override void Draw()
    {
        DrawSortOptions();
        ImGui.Separator();
        DrawHideDisabledSets();
        ImGui.Separator();
        DrawHideSpecificSets();
    }

    private void DrawSortOptions()
    {
        var chosenSortOrder = SortOptions.Draw("Sort sets", configuration.SetSortOrder);
        if (chosenSortOrder != configuration.SetSortOrder)
        {
            configuration.SetSortOrder = chosenSortOrder;
            configuration.Save();
        }
    }

    private void DrawHideDisabledSets()
    {
        var hideDisabledSets = configuration.HideDisabledSets;
        if (ImGui.Checkbox("Hide disabled sets", ref hideDisabledSets))
        {
            configuration.HideDisabledSets = hideDisabledSets;
            configuration.Save();
        }

        Tooltip.ShowOnHover("Hides the greyed out sets that belong to another Grand Company");
    }

    private void DrawHideSpecificSets()
    {
        ImGui.TextUnformatted("Hide specific sets");
        searchBox.DrawFullWidth();

        if (ImGui.BeginChild("sets"))
        {
            DrawSetCheckboxes();
        }

        ImGui.EndChild();
    }

    private void DrawSetCheckboxes()
    {
        foreach (var set in bardingCatalog.GetFullSets(configuration.SetSortOrder))
        {
            if (Chocobo.OwnsAllPieces(set) && searchBox.Matches(set))
            {
                DrawSetCheckbox(set);
            }
        }
    }

    private void DrawSetCheckbox(BardingSet set)
    {
        var isHidden = configuration.HiddenSetIds.Contains(set.Id);
        if (!ImGui.Checkbox($"{set.Name}##{set.Id}", ref isHidden))
        {
            return;
        }

        if (isHidden)
        {
            configuration.HideSet(set);
        }
        else
        {
            configuration.ShowSet(set);
        }
    }
}
