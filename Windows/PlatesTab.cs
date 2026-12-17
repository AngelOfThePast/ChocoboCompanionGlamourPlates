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

public sealed class PlatesTab(Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, LargeText largeText)
{
    private readonly CenteredRows centeredRows = new();
    private readonly ScrollArea scrollArea = new();
    private readonly SearchBox searchBox = new("Search glamour plates");
    private readonly PlateEditor plateEditor = new(configuration);

    public void Draw()
    {
        centeredRows.StartFrame();
        DrawToolbar();
        ImGui.Separator();

        if (scrollArea.Start(centeredRows.WidestRow))
        {
            DrawPlates();
        }

        scrollArea.End();
    }

    private void DrawToolbar()
    {
        centeredRows.StartRow("toolbar");
        searchBox.Draw();

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
        {
            configuration.AddPlate(Chocobo.ReadWornBarding());
            searchBox.Clear();
        }

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
        {
            settingsWindow.OpenPlates();
        }

        centeredRows.EndRow();
    }

    private void DrawPlates()
    {
        var plates = FindPlates();
        if (plates.Count == 0)
        {
            DrawMessage("No glamour plates saved yet.");
            return;
        }

        var matchingPlates = plates.Where(searchBox.Matches).ToList();
        if (matchingPlates.Count == 0)
        {
            DrawMessage("No glamour plates match.");
            return;
        }

        var worn = Chocobo.ReadWornBarding();
        foreach (var plate in matchingPlates)
        {
            if (plate != matchingPlates[0])
            {
                ImGui.Separator();
            }

            DrawPlate(plate, worn);
        }
    }

    private List<BardingSet> FindPlates()
    {
        var plates = new List<BardingSet>();
        var current = glamourSelection.FindCurrent();
        if (current != null)
        {
            plates.Add(current);
        }

        foreach (var plate in SortPlates())
        {
            if (!glamourSelection.IsCurrent(plate))
            {
                plates.Add(plate);
            }
        }

        return plates;
    }

    private IEnumerable<BardingSet> SortPlates()
    {
        if (configuration.PlateSortOrder == PlateSortOrder.Alphabetical)
        {
            return configuration.Plates.OrderBy(plate => plate.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return configuration.Plates.OrderBy(plate => plate.Number);
    }

    private void DrawMessage(string message)
    {
        centeredRows.StartRow("message");
        ImGui.TextDisabled(message);
        centeredRows.EndRow();
    }

    private void DrawPlate(BardingSet plate, BardingSet worn)
    {
        ImGui.PushID(plate.Id.ToString());
        ImGui.Spacing();

        DrawName(plate);
        DrawPieces(plate, worn);

        var isSavedPlate = configuration.Plates.Contains(plate);
        if (isSavedPlate)
        {
            DrawButtons(plate, worn);
        }

        ImGui.Spacing();
        ImGui.PopID();
    }

    private void DrawName(BardingSet plate)
    {
        centeredRows.StartRow("name");
        if (plateEditor.IsRenaming(plate))
        {
            plateEditor.DrawNameInput(plate);
        }
        else
        {
            largeText.Draw(plate.Name);
        }

        centeredRows.EndRow();
    }

    private void DrawPieces(BardingSet plate, BardingSet worn)
    {
        centeredRows.StartRow("pieces");
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            pieceIcons.StartPiece(slot);
            DrawPieceLabel(plate, worn, slot);
            pieceIcons.EndPieceWithIcon(plate, slot);
        }

        centeredRows.EndRow();
    }

    private void DrawPieceLabel(BardingSet plate, BardingSet worn, BardingSlot slot)
    {
        var label = slot.ToString();
        if (!glamourSelection.IsCurrent(plate))
        {
            ImGui.TextUnformatted(label);
            return;
        }

        var isWorn = plate.PieceFor(slot) == worn.PieceFor(slot);
        if (isWorn)
        {
            ImGui.TextColored(ImGuiColors.HealerGreen, label);
            return;
        }

        ImGui.TextColored(ImGuiColors.DalamudRed, label);
        Tooltip.ShowOnHover(DescribeMissingPiece(plate, slot));
    }

    private string DescribeMissingPiece(BardingSet plate, BardingSlot slot)
    {
        var reasonNotWearable = bardingCatalog.FindReasonNotWearable(plate.PieceFor(slot));
        if (reasonNotWearable != null)
        {
            return reasonNotWearable;
        }

        return $"Open the {slot} list and click {ApplyButton.Label}";
    }

    private void DrawButtons(BardingSet plate, BardingSet worn)
    {
        centeredRows.StartRow("buttons");
        plateEditor.DrawRenameButton(plate);

        ImGui.SameLine();
        DrawUpdateButton(plate, worn);

        ImGui.SameLine();
        plateEditor.DrawDeleteButton(plate);

        if (!glamourSelection.IsCurrent(plate))
        {
            ImGui.SameLine();
            DrawSelectButton(plate);
        }

        centeredRows.EndRow();
    }

    private void DrawUpdateButton(BardingSet plate, BardingSet worn)
    {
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

    private void DrawSelectButton(BardingSet plate)
    {
        if (Buttons.DrawText("Apply Glamour", "Use this plate in the barding lists"))
        {
            glamourSelection.Select(plate);
        }
    }
}
