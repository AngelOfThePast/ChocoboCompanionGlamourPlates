using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using ChocoboCompanionGlamourPlates.Windows.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Colors;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class PlatesTab : GlamourTab
{
    private readonly Configuration configuration;
    private readonly SettingsWindow settingsWindow;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;
    private readonly PlateEditor plateEditor;

    public PlatesTab(Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, LargeText largeText) : base(pieceIcons, largeText)
    {
        this.configuration = configuration;
        this.settingsWindow = settingsWindow;
        this.glamourSelection = glamourSelection;
        this.bardingCatalog = bardingCatalog;
        plateEditor = new PlateEditor(configuration);
    }

    protected override string Title => "Glamour Plates";

    protected override SearchBox SearchBox { get; } = new("Search glamour plates");

    protected override string EmptyMessage => "No glamour plates saved yet.";

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        var glamours = new List<Glamour>();
        var current = glamourSelection.FindCurrent();
        if (current != null)
        {
            glamours.Add(current);
        }

        foreach (var plate in SortPlates())
        {
            if (!glamourSelection.IsCurrent(plate))
            {
                glamours.Add(plate);
            }
        }

        return glamours;
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
        {
            configuration.AddPlate(Chocobo.ReadWornBarding());
            SearchBox.Clear();
        }

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
        {
            settingsWindow.OpenPlates();
        }
    }

    protected override void DrawName(Glamour glamour)
    {
        if (plateEditor.IsRenaming(glamour))
        {
            plateEditor.DrawNameInput();
        }
        else
        {
            base.DrawName(glamour);
        }
    }

    protected override void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        if (!glamourSelection.IsCurrent(glamour))
        {
            base.DrawPieceLabel(glamour, slot);
            return;
        }

        var isWorn = glamour.PieceFor(slot) == Chocobo.ReadWornBarding().PieceFor(slot);
        if (isWorn)
        {
            ImGui.TextColored(ImGuiColors.HealerGreen, slot.ToString());
            return;
        }

        ImGui.TextColored(ImGuiColors.DalamudRed, slot.ToString());
        Tooltip.ShowOnHover(DescribeMissingPiece(glamour, slot));
    }

    protected override void DrawButtons(Glamour glamour)
    {
        // A chosen set is shown here too, but only saved plates can be edited.
        if (glamour is GlamourPlate plate)
        {
            DrawPlateButtons(plate);
        }
    }

    private IEnumerable<GlamourPlate> SortPlates()
    {
        if (configuration.PlateSortOrder == PlateSortOrder.Alphabetical)
        {
            return configuration.Plates.OrderBy(plate => plate.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return configuration.Plates.OrderBy(plate => plate.Number);
    }

    private string DescribeMissingPiece(Glamour glamour, BardingSlot slot)
    {
        var reasonNotWearable = bardingCatalog.FindReasonNotWearable(glamour.PieceFor(slot));
        if (reasonNotWearable != null)
        {
            return reasonNotWearable;
        }

        return $"Open the {slot} list and click {ApplyButton.Label}";
    }

    private void DrawPlateButtons(GlamourPlate plate)
    {
        CenteredRows.StartRow("buttons");
        plateEditor.DrawRenameButton(plate);

        ImGui.SameLine();
        DrawUpdateButton(plate);

        ImGui.SameLine();
        plateEditor.DrawDeleteButton(plate);

        if (!glamourSelection.IsCurrent(plate))
        {
            ImGui.SameLine();
            DrawSelectButton(plate);
        }

        CenteredRows.EndRow();
    }

    private void DrawUpdateButton(GlamourPlate plate)
    {
        var worn = Chocobo.ReadWornBarding();
        if (plate.HasSamePieces(worn))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.SyncAlt, "Matches what your chocobo is wearing");
            return;
        }

        if (Buttons.DrawIcon(FontAwesomeIcon.SyncAlt, "Update this plate to what your chocobo is wearing"))
        {
            configuration.UpdatePlate(plate, worn);
        }
    }

    private void DrawSelectButton(GlamourPlate plate)
    {
        if (Buttons.DrawText(SelectLabel, "Use this plate in the barding lists"))
        {
            glamourSelection.Select(plate);
        }
    }
}
