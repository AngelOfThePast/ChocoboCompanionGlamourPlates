using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Components;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Utility;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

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
        scrollArea.Draw(centeredRows.WidestRow, DrawSavedSets);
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

    private void DrawSavedSets()
    {
        var shownSets = FindShownSets();
        if (shownSets.Count == 0)
        {
            centeredRows.Draw("message", () => ImGui.TextDisabled("No glamour plates saved yet."));
            return;
        }

        var matchingSets = shownSets.Where(MatchesSearch).ToArray();
        if (matchingSets.Length == 0)
        {
            centeredRows.Draw("message", () => ImGui.TextDisabled("No glamour plates match."));
            return;
        }

        var worn = Chocobo.ReadWornBarding();
        foreach (var set in matchingSets)
        {
            if (set != matchingSets[0])
                ImGui.Separator();
            DrawSet(set, worn);
        }
    }

    private List<BardingSet> FindShownSets()
    {
        var shownSets = SortPlates(configuration.Sets).Where(set => !glamourSelection.IsCurrent(set)).ToList();
        if (glamourSelection.Current is { } current)
            shownSets.Insert(0, current);
        return shownSets;
    }

    private IEnumerable<BardingSet> SortPlates(IEnumerable<BardingSet> plates) =>
        configuration.PlateSortOrder == PlateSortOrder.Alphabetical
            ? plates.OrderBy(plate => plate.Name, StringComparer.CurrentCultureIgnoreCase)
            : plates.OrderBy(plate => plate.Number);

    private bool IsSavedPlate(BardingSet set) => configuration.Sets.Contains(set);

    private bool MatchesSearch(BardingSet set) =>
        set.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase);

    private void DrawSet(BardingSet set, BardingSet worn)
    {
        ImGui.PushID(set.Id.ToString());
        ImGui.Spacing();
        centeredRows.Draw("name", () => plateEditor.DrawName(set, () => DrawName(set)));
        centeredRows.Draw("pieces", () => pieceIcons.Draw(set, slot => DrawPieceLabel(set, worn, slot)));
        if (IsSavedPlate(set))
            centeredRows.Draw("buttons", () => DrawButtons(set, worn));
        ImGui.PopID();
        ImGui.Spacing();
    }

    private void DrawName(BardingSet set)
    {
        using var font = nameFont.Push();
        ImGui.TextUnformatted(set.Name);
    }

    private void DrawButtons(BardingSet set, BardingSet worn)
    {
        plateEditor.DrawRenameButton(set);
        ImGui.SameLine();
        DrawUpdateButton(set, worn);
        ImGui.SameLine();
        plateEditor.DrawDeleteButton(set);
        if (glamourSelection.IsCurrent(set))
            return;

        ImGui.SameLine();
        DrawSelectButton(set);
    }

    private void DrawUpdateButton(BardingSet set, BardingSet worn)
    {
        var isUpToDate = set.HasSamePieces(worn);
        ImGui.BeginDisabled(isUpToDate);
        if (ImGuiComponents.IconButton(FontAwesomeIcon.SyncAlt))
            Update(set, worn);
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(isUpToDate ? "Matches what your chocobo is wearing" : "Update this plate to what your chocobo is wearing");
    }

    private void DrawPieceLabel(BardingSet set, BardingSet worn, BardingSlot slot)
    {
        if (!glamourSelection.IsCurrent(set))
            ImGui.TextUnformatted(slot.ToString());
        else if (set.PieceFor(slot) == worn.PieceFor(slot))
            ImGui.TextColored(ImGuiColors.HealerGreen, slot.ToString());
        else
            DrawMissingPieceLabel(set, slot);
    }

    private void DrawMissingPieceLabel(BardingSet set, BardingSlot slot)
    {
        ImGui.TextColored(ImGuiColors.DalamudRed, slot.ToString());
        if (!ImGui.IsItemHovered())
            return;

        ImGui.SetTooltip(bardingCatalog.FindReasonNotWearable(set.PieceFor(slot)) ?? $"Open the {slot} list and click Apply Glamour Barding");
    }

    private void DrawSelectButton(BardingSet set)
    {
        if (ImGui.Button("Apply Glamour"))
            glamourSelection.Select(set);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Use this plate in the barding lists");
    }

    private void AddWornBarding()
    {
        var set = Chocobo.ReadWornBarding();
        set.Number = configuration.FindNextPlateNumber();
        set.Name = BardingSet.DefaultNameFor(set.Number);
        configuration.Sets.Add(set);
        searchText = string.Empty;
        pluginInterface.SavePluginConfig(configuration);
    }

    private void Update(BardingSet set, BardingSet worn)
    {
        set.CopyPiecesFrom(worn);
        pluginInterface.SavePluginConfig(configuration);
    }
}
