using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingSetsSettingsPage : SettingsPageBase
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly BardingCatalog Catalog;
    private readonly SearchBox Search = new("Search barding sets");

    #endregion

    #region Properties

    public override string Title => "Barding Sets";

    #endregion

    #region Constructors

    public BardingSetsSettingsPage(Configuration saved_settings, BardingCatalog catalog)
    {
        this.SavedSettings = saved_settings;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort barding sets", this.SavedSettings.BardingSetOrder);
        if (chosenSortOrder != this.SavedSettings.BardingSetOrder)
        {
            this.SavedSettings.BardingSetOrder = chosenSortOrder;
            this.SavedSettings.Save();
        }

        ImGui.Separator();
        var hideDisabledBardingSets = this.SavedSettings.HideDisabledBardingSets;
        if (ImGui.Checkbox("Hide disabled barding sets", ref hideDisabledBardingSets))
        {
            this.SavedSettings.HideDisabledBardingSets = hideDisabledBardingSets;
            this.SavedSettings.Save();
        }

        Tooltip.ShowOnHover("Hides the greyed out barding sets that belong to another Grand Company");

        ImGui.Separator();
        ImGui.TextUnformatted("Hide specific barding sets");
        this.Search.Draw(SearchBox.FullWidth);
        if (ImGui.BeginChild("bardingSets"))
        {
            foreach (var bardingSet in this.Catalog.GetOwnedBardingSets(this.SavedSettings.BardingSetOrder)
                                                   .Where(s => this.Search.Matches(s)))
            {
                var isHidden = this.SavedSettings.HiddenBardingSetIds.Contains(bardingSet.Id);
                if (ImGui.Checkbox($"{bardingSet.Name}##{bardingSet.Id}", ref isHidden))
                {
                    if (isHidden)
                    {
                        this.SavedSettings.HiddenBardingSetIds.Add(bardingSet.Id);
                    }
                    else
                    {
                        this.SavedSettings.HiddenBardingSetIds.Remove(bardingSet.Id);
                    }

                    this.SavedSettings.Save();
                }
            }
        }

        ImGui.EndChild();
    }

    #endregion
}
