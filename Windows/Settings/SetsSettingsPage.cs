using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsSettingsPage(Configuration configuration, BardingCatalog barding_catalog) : SettingsPage
{
    #region Fields

    private readonly SearchBox SearchBox = new("Search sets");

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
        this.SearchBox.DrawFullWidth();
        if (ImGui.BeginChild("sets"))
        {
            foreach (var bardingSet in barding_catalog.GetOwnedSets(configuration.SetSortOrder)
                                                      .Where(s => this.SearchBox.Matches(s)))
            {
                var isHidden = configuration.HiddenSetIds.Contains(bardingSet.Id);
                if (ImGui.Checkbox($"{bardingSet.Name}##{bardingSet.Id}", ref isHidden))
                {
                    if (isHidden)
                    {
                        configuration.HiddenSetIds.Add(bardingSet.Id);
                    }
                    else
                    {
                        configuration.HiddenSetIds.Remove(bardingSet.Id);
                    }

                    configuration.Save();
                }
            }
        }

        ImGui.EndChild();
    }

    #endregion
}
