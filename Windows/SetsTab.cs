using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsTab : GlamourTab
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly SettingsWindow SettingsScreen;
    private readonly GlamourSelection Selection;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Properties

    protected override string Title => "Sets";

    protected override SearchBox Search { get; } = new("Search sets");

    protected override string EmptyMessage => "No sets to show.";

    #endregion

    #region Constructors

    public SetsTab(Configuration saved_settings, SettingsWindow settings_screen, GlamourSelection selection, BardingCatalog catalog, PieceIcons icons, LargeText large_font) : base(icons, large_font)
    {
        this.SavedSettings = saved_settings;
        this.SettingsScreen = settings_screen;
        this.Selection = selection;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        return this.Catalog.GetOwnedSets(this.SavedSettings.SetOrder)
                           .Where(s => !this.SavedSettings.HiddenSetIds.Contains(s.Id) &&
                                       (!this.SavedSettings.HideDisabledSets ||
                                        !this.IsGreyedOut(s)))
                           .ToList<Glamour>();
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
        {
            this.SettingsScreen.OpenSets();
        }
    }

    protected override bool IsGreyedOut(Glamour glamour)
    {
        return this.Catalog.TryFindReasonNotWearable(glamour, out _);
    }

    protected override void DrawButtons(Glamour glamour)
    {
        this.RowCentering.StartRow("buttons");

        if (this.Selection.IsCurrent(glamour))
        {
            Buttons.DrawDisabledText(SelectLabel, "Already chosen, at the top of Glamour Plates");
        }
        else if (this.Catalog.TryFindReasonNotWearable(glamour, out var reasonNotWearable))
        {
            Buttons.DrawDisabledText(SelectLabel, reasonNotWearable);
        }
        else if (Buttons.DrawText(SelectLabel, "Use this set and show it at the top of Glamour Plates"))
        {
            this.Selection.Select(glamour);
        }

        ImGui.SameLine();
        if (this.SavedSettings.Plates.Exists(p => p.Name == glamour.Name &&
                                                  p.HasSamePieces(glamour)))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this set to your glamour plates"))
        {
            var newPlate = this.SavedSettings.AddPlate(glamour, glamour.Name);
            if (this.Selection.IsCurrent(glamour))
            {
                this.Selection.Select(newPlate);
            }
        }

        this.RowCentering.EndRow();
    }

    #endregion
}
