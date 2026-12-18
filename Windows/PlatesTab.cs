using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Colors;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesTab : TabBase
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly SettingsWindow SettingsScreen;
    private readonly OutfitSelection Selection;
    private readonly BardingCatalog Catalog;
    private readonly PlateEditor Editor;

    #endregion

    #region Properties

    protected override string Title => "Glamour Plates";

    protected override SearchBox Search { get; } = new("Search glamour plates");

    protected override string EmptyMessage => "No glamour plates saved yet.";

    #endregion

    #region Constructors

    public PlatesTab(Configuration saved_settings, SettingsWindow settings_screen, OutfitSelection selection, BardingCatalog catalog, BardingIcons icons, LargeText large_font) : base(icons, large_font)
    {
        this.SavedSettings = saved_settings;
        this.SettingsScreen = settings_screen;
        this.Selection = selection;
        this.Catalog = catalog;
        this.Editor = new PlateEditor(saved_settings);
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Outfit> FindOutfits()
    {
        var outfits = new List<Outfit>();
        if (this.Selection.TryFindCurrent(out var current))
        {
            outfits.Add(current);
        }

        var otherPlates = this.SavedSettings.Plates.Where(p => !this.Selection.IsCurrent(p));
        if (this.SavedSettings.PlateOrder == PlateSortOrder.Alphabetical)
        {
            outfits.AddRange(otherPlates.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase));
        }
        else
        {
            outfits.AddRange(otherPlates.OrderBy(p => p.Number));
        }
        return outfits;
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
        {
            this.SavedSettings.AddPlate(Chocobo.ReadWornBarding());
            this.Search.Clear();
        }

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
        {
            this.SettingsScreen.OpenPlates();
        }
    }

    protected override void DrawName(Outfit outfit)
    {
        if (this.Editor.IsRenaming(outfit))
        {
            this.Editor.DrawNameInput();
        }
        else
        {
            base.DrawName(outfit);
        }
    }

    protected override void DrawBardingLabel(Outfit outfit, BardingSlot slot)
    {
        if (!this.Selection.IsCurrent(outfit))
        {
            base.DrawBardingLabel(outfit, slot);
        }
        else
        {
            var barding = outfit.BardingFor(slot);
            if (barding == Chocobo.ReadWornBarding().BardingFor(slot))
            {
                ImGui.TextColored(ImGuiColors.HealerGreen, slot.ToString());
            }
            else
            {
                ImGui.TextColored(ImGuiColors.DalamudRed, slot.ToString());
                if (this.Catalog.TryFindReasonNotWearable(barding, out var reasonNotWearable))
                {
                    Tooltip.ShowOnHover(reasonNotWearable);
                }
                else
                {
                    Tooltip.ShowOnHover($"Open the {slot} list and click {ApplyButton.Label}");
                }
            }
        }
    }

    protected override void DrawButtons(Outfit outfit)
    {
        // A chosen set is shown here too, but only saved plates can be edited.
        if (this.SavedSettings.TryFindPlate(outfit.Id, out var plate))
        {
            this.RowCentering.StartRow("buttons");
            this.Editor.DrawRenameButton(plate);

            ImGui.SameLine();
            var worn = Chocobo.ReadWornBarding();
            if (plate.HasSameBardings(worn))
            {
                Buttons.DrawDisabledIcon(FontAwesomeIcon.SyncAlt, "Matches what your chocobo is wearing");
            }
            else if (Buttons.DrawIcon(FontAwesomeIcon.SyncAlt, "Update this plate to what your chocobo is wearing"))
            {
                plate.CopyBardingsFrom(worn);
                this.SavedSettings.Save();
            }

            ImGui.SameLine();
            this.Editor.DrawDeleteButton(plate);

            if (!this.Selection.IsCurrent(plate))
            {
                ImGui.SameLine();
                if (Buttons.DrawText(SelectLabel, "Use this plate in the barding lists"))
                {
                    this.Selection.Select(plate);
                }
            }

            this.RowCentering.EndRow();
        }
    }

    #endregion
}
