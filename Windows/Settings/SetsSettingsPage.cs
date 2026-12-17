using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsSettingsPage : SettingsPage
{
    #region Fields

    private readonly Configuration Configuration;
    private readonly BardingCatalog BardingCatalog;
    private readonly SearchBox SearchBox = new("Search sets");

    #endregion

    #region Properties

    public override string Title => "Sets";

    #endregion

    #region Constructors

    public SetsSettingsPage(Configuration configuration, BardingCatalog barding_catalog)
    {
        this.Configuration = configuration;
        this.BardingCatalog = barding_catalog;
    }

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort sets", this.Configuration.SetSortOrder);
        if (chosenSortOrder != this.Configuration.SetSortOrder)
        {
            this.Configuration.SetSortOrder = chosenSortOrder;
            this.Configuration.Save();
        }

        ImGui.Separator();
        var hideDisabledSets = this.Configuration.HideDisabledSets;
        if (ImGui.Checkbox("Hide disabled sets", ref hideDisabledSets))
        {
            this.Configuration.HideDisabledSets = hideDisabledSets;
            this.Configuration.Save();
        }

        Tooltip.ShowOnHover("Hides the greyed out sets that belong to another Grand Company");

        ImGui.Separator();
        ImGui.TextUnformatted("Hide specific sets");
        this.SearchBox.DrawFullWidth();
        if (ImGui.BeginChild("sets"))
        {
            foreach (var bardingSet in this.BardingCatalog.GetOwnedSets(this.Configuration.SetSortOrder)
                                                      .Where(s => this.SearchBox.Matches(s)))
            {
                var isHidden = this.Configuration.HiddenSetIds.Contains(bardingSet.Id);
                if (ImGui.Checkbox($"{bardingSet.Name}##{bardingSet.Id}", ref isHidden))
                {
                    if (isHidden)
                    {
                        this.Configuration.HiddenSetIds.Add(bardingSet.Id);
                    }
                    else
                    {
                        this.Configuration.HiddenSetIds.Remove(bardingSet.Id);
                    }

                    this.Configuration.Save();
                }
            }
        }

        ImGui.EndChild();
    }

    #endregion
}
