using System;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using ChocoboCompanionGlamourPlates.Windows.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Utility;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class SetsTab(Configuration configuration, SettingsWindow settingsWindow, BardingCatalog bardingCatalog, GlamourSelection glamourSelection, PieceIcons pieceIcons, IFontHandle nameFont, IDalamudPluginInterface pluginInterface)
{
    private const int MaxSearchLength = 40;
    private const float SearchWidth = 200;

    private readonly CenteredRows centeredRows = new();
    private readonly ScrollArea scrollArea = new();
    private string searchText = string.Empty;

    public void Draw()
    {
        centeredRows.StartFrame();
        centeredRows.Draw("search", DrawSearch);
        ImGui.Separator();
        scrollArea.Draw(centeredRows.WidestRow, DrawOwnedBardings);
    }

    private void DrawSearch()
    {
        ImGui.SetNextItemWidth(SearchWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputTextWithHint("##search", "Search sets", ref searchText, MaxSearchLength);
        ImGui.SameLine();
        if (ImGuiComponents.IconButton(FontAwesomeIcon.Cog))
            settingsWindow.OpenSets();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Sort or hide sets");
    }

    private void DrawOwnedBardings()
    {
        var matchingBardings = bardingCatalog.GetFullSets(configuration.SetSortOrder).Where(IsShown).Where(MatchesSearch).ToArray();
        if (matchingBardings.Length == 0)
        {
            centeredRows.Draw("message", () => ImGui.TextDisabled("No sets to show."));
            return;
        }

        foreach (var barding in matchingBardings)
        {
            if (barding != matchingBardings[0])
                ImGui.Separator();
            DrawBarding(barding);
        }
    }

    private bool IsShown(BardingSet barding)
    {
        if (!Chocobo.OwnsAllPieces(barding) || configuration.HiddenSetIds.Contains(barding.Id))
            return false;
        return !configuration.HideDisabledSets || bardingCatalog.FindReasonNotWearable(barding) == null;
    }

    private bool MatchesSearch(BardingSet barding) =>
        barding.Name.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase);

    private void DrawBarding(BardingSet barding)
    {
        var reasonNotToApply = FindReasonNotToApply(barding);
        var isWearable = bardingCatalog.FindReasonNotWearable(barding) == null;

        ImGui.PushID(barding.Id.ToString());
        ImGui.Spacing();
        ImGui.BeginDisabled(!isWearable);
        centeredRows.Draw("name", () => DrawName(barding));
        centeredRows.Draw("pieces", () => pieceIcons.Draw(barding, slot => ImGui.TextUnformatted(slot.ToString())));
        ImGui.EndDisabled();
        centeredRows.Draw("buttons", () => DrawButtons(barding, reasonNotToApply));
        ImGui.Spacing();
        ImGui.PopID();
    }

    private string? FindReasonNotToApply(BardingSet barding) =>
        glamourSelection.IsCurrent(barding)
            ? "Already chosen, at the top of Glamour Plates"
            : bardingCatalog.FindReasonNotWearable(barding);

    private void DrawButtons(BardingSet barding, string? reasonNotToApply)
    {
        DrawApplyButton(barding, reasonNotToApply);
        ImGui.SameLine();
        DrawAddButton(barding);
    }

    private void DrawAddButton(BardingSet barding)
    {
        var isAlreadyPlate = configuration.Plates.Exists(plate => plate.Name == barding.Name && plate.HasSamePieces(barding));
        ImGui.BeginDisabled(isAlreadyPlate);
        if (ImGuiComponents.IconButton(FontAwesomeIcon.Plus))
            AddAsPlate(barding);
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(isAlreadyPlate ? "Already in your glamour plates" : "Add this set to your glamour plates");
    }

    private void AddAsPlate(BardingSet barding)
    {
        var plate = new BardingSet { Number = configuration.FindNextPlateNumber(), Name = barding.Name };
        plate.CopyPiecesFrom(barding);
        configuration.Plates.Add(plate);
        pluginInterface.SavePluginConfig(configuration);

        if (glamourSelection.IsCurrent(barding))
            glamourSelection.Select(plate);
    }

    private void DrawApplyButton(BardingSet barding, string? reasonNotToApply)
    {
        ImGui.BeginDisabled(reasonNotToApply != null);
        if (ImGui.Button("Apply Glamour"))
            glamourSelection.Select(barding);
        ImGui.EndDisabled();
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(reasonNotToApply ?? "Use this set and show it at the top of Glamour Plates");
    }

    private void DrawName(BardingSet barding)
    {
        using var font = nameFont.Push();
        ImGui.TextUnformatted(barding.Name);
    }
}
