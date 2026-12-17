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
using Dalamud.Interface.Components;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Utility;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class PlatesTab(
    Configuration configuration,
    SettingsWindow settingsWindow,
    GlamourSelection glamourSelection,
    BardingCatalog bardingCatalog,
    PieceIcons pieceIcons,
    IFontHandle nameFont,
    IDalamudPluginInterface pluginInterface)
{
    private const int MaxSearchLength = 40;
    private const float SearchWidth = 200;

    private readonly CenteredRows centeredRows = new();
    private readonly ScrollArea scrollArea = new();
    private readonly PlateEditor plateEditor = new(configuration, pluginInterface);
    private string searchText = string.Empty;

    public void Draw()
    {
        centeredRows.StartFrame();
        centeredRows.Draw("toolbar", DrawToolbar);
        ImGui.Separator();
        scrollArea.Draw(centeredRows.WidestRow, DrawPlates);
    }

    private void DrawToolbar()
    {
        ImGui.SetNextItemWidth(SearchWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputTextWithHint("##search", "Search glamour plates", ref searchText, MaxSearchLength);
        ImGui.SameLine();
        if (ImGuiComponents.IconButton(FontAwesomeIcon.Plus))
            AddWornBarding();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Save what your chocobo is wearing as a new plate");
        ImGui.SameLine();
        if (ImGuiComponents.IconButton(FontAwesomeIcon.Cog))
            settingsWindow.OpenPlates();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Sort or renumber plates");
    }

    private void DrawPlates()
    {
        var shownPlates = FindShownPlates();
        if (shownPlates.Count == 0)
        {
            centeredRows.Draw("message", () => ImGui.TextDisabled("No glamour plates saved yet."));
            return;
        }

        var matchingPlates = shownPlates.Where(MatchesSearch).ToArray();
        if (matchingPlates.Length == 0)
        {
            centeredRows.Draw("message", () => ImGui.TextDisabled("No glamour plates match."));
            return;
        }

        var worn = Chocobo.ReadWornBarding();
        foreach (var plate in matchingPlates)
        {
            if (plate != matchingPlates[0])
                ImGui.Separator();
            DrawPlate(plate, worn);
        }
    }

    private List<BardingSet> FindShownPlates()
    {
        var shownPlates = SortPlates(configuration.Plates).Where(plate => !glamourSelection.IsCurrent(plate)).ToList();
        if (glamourSelection.Current is { } current)
            shownPlates.Insert(0, current);
        return shownPlates;
    }

    private IEnumerable<BardingSet> SortPlates(IEnumerable<BardingSet> plates) =>
        configuration.PlateSortOrder == PlateSortOrder.Alphabetical
            ? plates.OrderBy(plate => plate.Name, StringComparer.CurrentCultureIgnoreCase)
            : plates.OrderBy(plate => plate.Number);

    private bool IsSavedPlate(BardingSet plate) => configuration.Plates.Contains(plate);

    private bool MatchesSearch(BardingSet plate) =>
        plate.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase);

    private void DrawPlate(BardingSet plate, BardingSet worn)
    {
        ImGui.PushID(plate.Id.ToString());
        ImGui.Spacing();
        centeredRows.Draw("name", () => plateEditor.DrawName(plate, () => DrawName(plate)));
        centeredRows.Draw("pieces", () => pieceIcons.Draw(plate, slot => DrawPieceLabel(plate, worn, slot)));
        if (IsSavedPlate(plate))
            centeredRows.Draw("buttons", () => DrawButtons(plate, worn));
        ImGui.PopID();
        ImGui.Spacing();
    }

    private void DrawName(BardingSet plate)
    {
        using var font = nameFont.Push();
        ImGui.TextUnformatted(plate.Name);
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
        DrawSelectButton(plate);
    }

    private void DrawUpdateButton(BardingSet plate, BardingSet worn)
    {
        var isUpToDate = plate.HasSamePieces(worn);
        ImGui.BeginDisabled(isUpToDate);
        if (ImGuiComponents.IconButton(FontAwesomeIcon.SyncAlt))
            Update(plate, worn);
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(isUpToDate ? "Matches what your chocobo is wearing" : "Update this plate to what your chocobo is wearing");
    }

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
        if (!ImGui.IsItemHovered())
            return;

        ImGui.SetTooltip(bardingCatalog.FindReasonNotWearable(plate.PieceFor(slot)) ?? $"Open the {slot} list and click Apply Glamour Barding");
    }

    private void DrawSelectButton(BardingSet plate)
    {
        if (ImGui.Button("Apply Glamour"))
            glamourSelection.Select(plate);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Use this plate in the barding lists");
    }

    private void AddWornBarding()
    {
        var plate = Chocobo.ReadWornBarding();
        plate.Number = configuration.FindNextPlateNumber();
        plate.Name = BardingSet.DefaultNameFor(plate.Number);
        configuration.Plates.Add(plate);
        searchText = string.Empty;
        pluginInterface.SavePluginConfig(configuration);
    }

    private void Update(BardingSet plate, BardingSet worn)
    {
        plate.CopyPiecesFrom(worn);
        pluginInterface.SavePluginConfig(configuration);
    }
}
