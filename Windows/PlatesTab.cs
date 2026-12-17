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

    private readonly Configuration configuration;
    private readonly SettingsWindow settingsWindow;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;
    private readonly PlateEditor plateEditor;

    #endregion

    #region Properties

    protected override string Title => "Glamour Plates";

    protected override SearchBox SearchBox { get; } = new("Search glamour plates");

    protected override string EmptyMessage => "No glamour plates saved yet.";

    #endregion

    #region Constructors

    public PlatesTab(Configuration configuration, SettingsWindow settings_window, GlamourSelection glamour_selection, BardingCatalog barding_catalog, PieceIcons piece_icons, LargeText large_text) : base(piece_icons, large_text)
    {
        this.configuration = configuration;
        this.settingsWindow = settings_window;
        this.glamourSelection = glamour_selection;
        this.bardingCatalog = barding_catalog;
        this.plateEditor = new PlateEditor(configuration);
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        var glamours = new List<Glamour>();
        var current = this.glamourSelection.FindCurrent();
        if (current != null)
        {
            glamours.Add(current);
        }

        var plates = this.configuration.Plates.OrderBy(p => p.Number);
        if (this.configuration.PlateSortOrder == PlateSortOrder.Alphabetical)
        {
            plates = this.configuration.Plates.OrderBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        glamours.AddRange(plates.Where(p => !this.glamourSelection.IsCurrent(p)));
        return glamours;
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
        {
            this.configuration.AddPlate(Chocobo.ReadWornBarding());
            this.SearchBox.Clear();
        }

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
        {
            this.settingsWindow.OpenPlates();
        }
    }

    protected override void DrawName(Glamour glamour)
    {
        if (this.plateEditor.IsRenaming(glamour))
        {
            this.plateEditor.DrawNameInput();
        }
        else
        {
            base.DrawName(glamour);
        }
    }

    protected override void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        if (!this.glamourSelection.IsCurrent(glamour))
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
        var reasonNotWearable = this.bardingCatalog.FindReasonNotWearable(piece);
        if (reasonNotWearable != null)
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
        if (glamour is not GlamourPlate plate)
        {
            return;
        }

        this.CenteredRows.StartRow("buttons");
        this.plateEditor.DrawRenameButton(plate);

        ImGui.SameLine();
        var worn = Chocobo.ReadWornBarding();
        if (plate.HasSamePieces(worn))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.SyncAlt, "Matches what your chocobo is wearing");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.SyncAlt, "Update this plate to what your chocobo is wearing"))
        {
            plate.CopyPiecesFrom(worn);
            this.configuration.Save();
        }

        ImGui.SameLine();
        this.plateEditor.DrawDeleteButton(plate);

        if (!this.glamourSelection.IsCurrent(plate))
        {
            ImGui.SameLine();
            if (Buttons.DrawText(SelectLabel, "Use this plate in the barding lists"))
            {
                this.glamourSelection.Select(plate);
            }
        }

        this.CenteredRows.EndRow();
    }

    #endregion
}
