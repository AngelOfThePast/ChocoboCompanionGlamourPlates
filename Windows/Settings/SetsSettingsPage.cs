using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsSettingsPage : SettingsPage
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly BardingCatalog Catalog;
    private readonly SearchBox Search = new("Search sets");

    #endregion

    #region Properties

    public override string Title => "Sets";

    #endregion

    #region Constructors

    public SetsSettingsPage(Configuration saved_settings, BardingCatalog catalog)
    {
        this.SavedSettings = saved_settings;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort sets", this.SavedSettings.SetOrder);
        if (chosenSortOrder != this.SavedSettings.SetOrder)
        {
            this.SavedSettings.SetOrder = chosenSortOrder;
            this.SavedSettings.Save();
        }

        ImGui.Separator();
        var hideDisabledSets = this.SavedSettings.HideDisabledSets;
        if (ImGui.Checkbox("Hide disabled sets", ref hideDisabledSets))
        {
            this.SavedSettings.HideDisabledSets = hideDisabledSets;
            this.SavedSettings.Save();
        }

        Tooltip.ShowOnHover("Hides the greyed out sets that belong to another Grand Company");

        ImGui.Separator();
        ImGui.TextUnformatted("Hide specific sets");
        this.Search.Draw(SearchBox.FullWidth);
        if (ImGui.BeginChild("sets"))
        {
            foreach (var bardingSet in this.Catalog.GetOwnedSets(this.SavedSettings.SetOrder)
                                                   .Where(s => this.Search.Matches(s)))
            {
                var isHidden = this.SavedSettings.HiddenSetIds.Contains(bardingSet.Id);
                if (ImGui.Checkbox($"{bardingSet.Name}##{bardingSet.Id}", ref isHidden))
                {
                    if (isHidden)
                    {
                        this.SavedSettings.HiddenSetIds.Add(bardingSet.Id);
                    }
                    else
                    {
                        this.SavedSettings.HiddenSetIds.Remove(bardingSet.Id);
                    }

                    this.SavedSettings.Save();
                }
            }
        }

        ImGui.EndChild();
    }

    #endregion
}
