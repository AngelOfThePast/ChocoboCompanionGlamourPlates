using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsTab : OutfitTab
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly SettingsWindow SettingsScreen;
    private readonly OutfitSelection Selection;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Properties

    protected override string Title => "Sets";

    protected override SearchBox Search { get; } = new("Search sets");

    protected override string EmptyMessage => "No sets to show.";

    #endregion

    #region Constructors

    public SetsTab(Configuration saved_settings, SettingsWindow settings_screen, OutfitSelection selection, BardingCatalog catalog, PieceIcons icons, LargeText large_font) : base(icons, large_font)
    {
        this.SavedSettings = saved_settings;
        this.SettingsScreen = settings_screen;
        this.Selection = selection;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Outfit> FindOutfits()
    {
        return this.Catalog.GetOwnedSets(this.SavedSettings.SetOrder)
                           .Where(s => !this.SavedSettings.HiddenSetIds.Contains(s.Id) &&
                                       (!this.SavedSettings.HideDisabledSets ||
                                        !this.IsGreyedOut(s)))
                           .ToList<Outfit>();
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
        {
            this.SettingsScreen.OpenSets();
        }
    }

    protected override bool IsGreyedOut(Outfit outfit)
    {
        return this.Catalog.TryFindReasonNotWearable(outfit, out _);
    }

    protected override void DrawButtons(Outfit outfit)
    {
        this.RowCentering.StartRow("buttons");

        if (this.Selection.IsCurrent(outfit))
        {
            Buttons.DrawDisabledText(SelectLabel, "Already chosen, at the top of Glamour Plates");
        }
        else if (this.Catalog.TryFindReasonNotWearable(outfit, out var reasonNotWearable))
        {
            Buttons.DrawDisabledText(SelectLabel, reasonNotWearable);
        }
        else if (Buttons.DrawText(SelectLabel, "Use this set and show it at the top of Glamour Plates"))
        {
            this.Selection.Select(outfit);
        }

        ImGui.SameLine();
        if (this.SavedSettings.Plates.Exists(p => p.Name == outfit.Name &&
                                                  p.HasSamePieces(outfit)))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this set to your glamour plates"))
        {
            var newPlate = this.SavedSettings.AddPlate(outfit, outfit.Name);
            if (this.Selection.IsCurrent(outfit))
            {
                this.Selection.Select(newPlate);
            }
        }

        this.RowCentering.EndRow();
    }

    #endregion
}
