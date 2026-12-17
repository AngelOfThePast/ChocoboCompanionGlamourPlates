using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsSettingsPage(Configuration configuration, BardingCatalog barding_catalog) : SettingsPage
{
    #region Fields

    private readonly SearchBox searchBox = new("Search sets");

    #endregion

    #region Properties

    public override string Title => "Sets";

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort sets", configuration.SetSortOrder);
        if (chosenSortOrder != configuration.SetSortOrder)
        {
            configuration.SetSortOrder = chosenSortOrder;
            configuration.Save();
        }

        ImGui.Separator();
        var hideDisabledSets = configuration.HideDisabledSets;
        if (ImGui.Checkbox("Hide disabled sets", ref hideDisabledSets))
        {
            configuration.HideDisabledSets = hideDisabledSets;
            configuration.Save();
        }

        Tooltip.ShowOnHover("Hides the greyed out sets that belong to another Grand Company");

        ImGui.Separator();
        ImGui.TextUnformatted("Hide specific sets");
        this.searchBox.DrawFullWidth();
        if (ImGui.BeginChild("sets"))
        {
            foreach (var set in barding_catalog.GetFullSets(configuration.SetSortOrder)
                                               .Where(s => Chocobo.OwnsAllPieces(s) &&
                                                           this.searchBox.Matches(s)))
            {
                var isHidden = configuration.HiddenSetIds.Contains(set.Id);
                if (ImGui.Checkbox($"{set.Name}##{set.Id}", ref isHidden))
                {
                    if (isHidden)
                    {
                        configuration.HiddenSetIds.Add(set.Id);
                    }
                    else
                    {
                        configuration.HiddenSetIds.Remove(set.Id);
                    }

                    configuration.Save();
                }
            }
        }

        ImGui.EndChild();
    }

    #endregion
}
