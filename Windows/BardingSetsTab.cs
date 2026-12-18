using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingSetsTab : TabBase
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly SettingsWindow SettingsScreen;
    private readonly OutfitSelection Selection;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Properties

    protected override string Title => "Barding Sets";

    protected override SearchBox Search { get; } = new("Search barding sets");

    protected override string EmptyMessage => "No barding sets to show.";

    #endregion

    #region Constructors

    public BardingSetsTab(Configuration saved_settings, SettingsWindow settings_screen, OutfitSelection selection, BardingCatalog catalog, BardingIcons icons, LargeText large_font) : base(icons, large_font)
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
        return this.Catalog.GetOwnedBardingSets(this.SavedSettings.BardingSetOrder)
                           .Where(s => !this.SavedSettings.HiddenBardingSetIds.Contains(s.Id) &&
                                       (!this.SavedSettings.HideDisabledBardingSets ||
                                        !this.IsGreyedOut(s)))
                           .ToList<Outfit>();
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide barding sets"))
        {
            this.SettingsScreen.OpenBardingSets();
        }
    }

    protected override bool IsGreyedOut(Outfit outfit) => this.Catalog.TryFindReasonNotWearable(outfit, out _);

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
        else if (Buttons.DrawText(SelectLabel, "Use this barding set and show it at the top of Glamour Plates"))
        {
            this.Selection.Select(outfit);
        }

        ImGui.SameLine();
        if (this.SavedSettings.Plates.Exists(p => p.Name == outfit.Name &&
                                                  p.HasSameBardings(outfit)))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this barding set to your glamour plates"))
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
