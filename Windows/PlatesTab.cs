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

public sealed class PlatesTab(
    Configuration configuration,
    SettingsWindow settingsWindow,
    GlamourSelection glamourSelection,
    BardingCatalog bardingCatalog,
    PieceIcons pieceIcons,
    LargeText largeText)
{
    private readonly GlamourList glamourList = new();
    private readonly SearchBox searchBox = new("Search glamour plates");
    private readonly PlateEditor plateEditor = new(configuration);

    public void Draw()
    {
        var plates = FindPlates();
        var emptyMessage = plates.Count == 0 ? "No glamour plates saved yet." : "No glamour plates match.";
        var worn = Chocobo.ReadWornBarding();
        glamourList.Draw(DrawToolbar, plates.Where(searchBox.Matches).ToArray(), emptyMessage, plate => DrawPlate(plate, worn));
    }

    private List<BardingSet> FindPlates()
    {
        var plates = SortPlates().Where(plate => !glamourSelection.IsCurrent(plate)).ToList();
        if (glamourSelection.Current is { } current)
            plates.Insert(0, current);
        return plates;
    }

    private IEnumerable<BardingSet> SortPlates() =>
        configuration.PlateSortOrder == PlateSortOrder.Alphabetical
            ? configuration.Plates.OrderBy(plate => plate.Name, StringComparer.CurrentCultureIgnoreCase)
            : configuration.Plates.OrderBy(plate => plate.Number);

    private void DrawToolbar()
    {
        searchBox.Draw();
        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Save what your chocobo is wearing as a new plate"))
            AddWornBarding();
        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or renumber plates"))
            settingsWindow.OpenPlates();
    }

    private void AddWornBarding()
    {
        configuration.AddPlate(Chocobo.ReadWornBarding());
        searchBox.Clear();
    }

    private void DrawPlate(BardingSet plate, BardingSet worn)
    {
        glamourList.DrawRow("name", () => plateEditor.DrawName(plate, () => largeText.Draw(plate.Name)));
        glamourList.DrawRow("pieces", () => pieceIcons.Draw(plate, slot => DrawPieceLabel(plate, worn, slot)));
        if (IsSavedPlate(plate))
            glamourList.DrawRow("buttons", () => DrawButtons(plate, worn));
    }

    private bool IsSavedPlate(BardingSet plate) => configuration.Plates.Contains(plate);

    private void DrawPieceLabel(BardingSet plate, BardingSet worn, BardingSlot slot)
    {
        if (!glamourSelection.IsCurrent(plate))
            ImGui.TextUnformatted(slot.ToString());
        else if (plate.PieceFor(slot) == worn.PieceFor(slot))
            ImGui.TextColored(ImGuiColors.HealerGreen, slot.ToString());
        else
            DrawMissingPieceLabel(plate, slot);
    }

    private void DrawMissingPieceLabel(BardingSet plate, BardingSlot slot)
    {
        ImGui.TextColored(ImGuiColors.DalamudRed, slot.ToString());
        Tooltip.ShowOnHover(
            bardingCatalog.FindReasonNotWearable(plate.PieceFor(slot))
            ?? $"Open the {slot} list and click {ApplyButton.Label}");
    }

    private void DrawButtons(BardingSet plate, BardingSet worn)
    {
        plateEditor.DrawRenameButton(plate);
        ImGui.SameLine();
        DrawUpdateButton(plate, worn);
        ImGui.SameLine();
        plateEditor.DrawDeleteButton(plate);
        if (glamourSelection.IsCurrent(plate))
            return;

        ImGui.SameLine();
        if (Buttons.DrawText("Apply Glamour", "Use this plate in the barding lists"))
            glamourSelection.Select(plate);
    }

    private void DrawUpdateButton(BardingSet plate, BardingSet worn)
    {
        var isUpToDate = plate.HasSamePieces(worn);
        var tooltip = isUpToDate ? "Matches what your chocobo is wearing" : "Update this plate to what your chocobo is wearing";
        if (Buttons.DrawIcon(FontAwesomeIcon.SyncAlt, tooltip, !isUpToDate))
            configuration.UpdatePlate(plate, worn);
    }
}
