using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Colors;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesTab : GlamourTab
{
    #region Fields

    private readonly Configuration Configuration;
    private readonly SettingsWindow SettingsWindow;
    private readonly GlamourSelection GlamourSelection;
    private readonly BardingCatalog BardingCatalog;
    private readonly PlateEditor PlateEditor;

    #endregion

    #region Properties

    protected override string Title => "Glamour Plates";

    protected override SearchBox SearchBox { get; } = new("Search glamour plates");

    protected override string EmptyMessage => "No glamour plates saved yet.";

    #endregion

    #region Constructors

    public PlatesTab(Configuration configuration, SettingsWindow settings_window, GlamourSelection glamour_selection, BardingCatalog barding_catalog, PieceIcons piece_icons, LargeText large_text) : base(piece_icons, large_text)
    {
        this.Configuration = configuration;
        this.SettingsWindow = settings_window;
        this.GlamourSelection = glamour_selection;
        this.BardingCatalog = barding_catalog;
        this.PlateEditor = new PlateEditor(configuration);
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        var glamours = new List<Glamour>();
        if (this.GlamourSelection.TryFindCurrent(out var current))
        {
            glamours.Add(current);
        }

        var otherPlates = this.Configuration.Plates.Where(p => !this.GlamourSelection.IsCurrent(p));
        if (this.Configuration.PlateSortOrder == PlateSortOrder.Alphabetical)
        {
            glamours.AddRange(otherPlates.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase));
        }
        else
        {
            glamours.AddRange(otherPlates.OrderBy(p => p.Number));
        }
        return glamours;
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
        {
            this.Configuration.AddPlate(Chocobo.ReadWornBarding());
            this.SearchBox.Clear();
        }

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
        {
            this.SettingsWindow.OpenPlates();
        }
    }

    protected override void DrawName(Glamour glamour)
    {
        if (this.PlateEditor.IsRenaming(glamour))
        {
            this.PlateEditor.DrawNameInput();
        }
        else
        {
            base.DrawName(glamour);
        }
    }

    protected override void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        if (!this.GlamourSelection.IsCurrent(glamour))
        {
            base.DrawPieceLabel(glamour, slot);
            return;
        }

        var piece = glamour.PieceFor(slot);
        if (piece == Chocobo.ReadWornBarding().PieceFor(slot))
        {
            ImGui.TextColored(ImGuiColors.HealerGreen, slot.ToString());
            return;
        }

        ImGui.TextColored(ImGuiColors.DalamudRed, slot.ToString());
        if (this.BardingCatalog.TryFindReasonNotWearable(piece, out var reasonNotWearable))
        {
            Tooltip.ShowOnHover(reasonNotWearable);
        }
        else
        {
            Tooltip.ShowOnHover($"Open the {slot} list and click {ApplyButton.Label}");
        }
    }

    protected override void DrawButtons(Glamour glamour)
    {
        // A chosen set is shown here too, but only saved plates can be edited.
        if (!this.Configuration.TryFindPlate(glamour.Id, out var plate))
        {
            return;
        }

        this.CenteredRows.StartRow("buttons");
        this.PlateEditor.DrawRenameButton(plate);

        ImGui.SameLine();
        var worn = Chocobo.ReadWornBarding();
        if (plate.HasSamePieces(worn))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.SyncAlt, "Matches what your chocobo is wearing");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.SyncAlt, "Update this plate to what your chocobo is wearing"))
        {
            plate.CopyPiecesFrom(worn);
            this.Configuration.Save();
        }

        ImGui.SameLine();
        this.PlateEditor.DrawDeleteButton(plate);

        if (!this.GlamourSelection.IsCurrent(plate))
        {
            ImGui.SameLine();
            if (Buttons.DrawText(SelectLabel, "Use this plate in the barding lists"))
            {
                this.GlamourSelection.Select(plate);
            }
        }

        this.CenteredRows.EndRow();
    }

    #endregion
}
