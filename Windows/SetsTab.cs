using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsTab : GlamourTab
{
    #region Fields

    private readonly Configuration configuration;
    private readonly SettingsWindow settingsWindow;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;

    #endregion

    #region Properties

    protected override string Title => "Sets";

    protected override SearchBox SearchBox { get; } = new("Search sets");

    protected override string EmptyMessage => "No sets to show.";

    #endregion

    #region Constructors

    public SetsTab(Configuration configuration, SettingsWindow settings_window, GlamourSelection glamour_selection, BardingCatalog barding_catalog, PieceIcons piece_icons, LargeText large_text) : base(piece_icons, large_text)
    {
        this.configuration = configuration;
        this.settingsWindow = settings_window;
        this.glamourSelection = glamour_selection;
        this.bardingCatalog = barding_catalog;
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        return this.bardingCatalog.GetFullSets(this.configuration.SetSortOrder)
                                  .Where(s => Chocobo.OwnsAllPieces(s) &&
                                              !this.configuration.HiddenSetIds.Contains(s.Id) &&
                                              (!this.configuration.HideDisabledSets ||
                                               !this.IsGreyedOut(s)))
                                  .ToList<Glamour>();
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
        {
            this.settingsWindow.OpenSets();
        }
    }

    protected override bool IsGreyedOut(Glamour glamour)
    {
        return this.bardingCatalog.FindReasonNotWearable(glamour) != null;
    }

    protected override void DrawButtons(Glamour glamour)
    {
        this.CenteredRows.StartRow("buttons");

        var reasonNotWearable = this.bardingCatalog.FindReasonNotWearable(glamour);
        if (this.glamourSelection.IsCurrent(glamour))
        {
            Buttons.DrawDisabledText(SelectLabel, "Already chosen, at the top of Glamour Plates");
        }
        else if (reasonNotWearable != null)
        {
            Buttons.DrawDisabledText(SelectLabel, reasonNotWearable);
        }
        else if (Buttons.DrawText(SelectLabel, "Use this set and show it at the top of Glamour Plates"))
        {
            this.glamourSelection.Select(glamour);
        }

        ImGui.SameLine();
        if (this.configuration.Plates.Exists(p => p.Name == glamour.Name &&
                                                  p.HasSamePieces(glamour)))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this set to your glamour plates"))
        {
            var newPlate = this.configuration.AddPlate(glamour, glamour.Name);
            if (this.glamourSelection.IsCurrent(glamour))
            {
                this.glamourSelection.Select(newPlate);
            }
        }

        this.CenteredRows.EndRow();
    }

    #endregion
}
