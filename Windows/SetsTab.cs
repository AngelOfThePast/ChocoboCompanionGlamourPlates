using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using ChocoboCompanionGlamourPlates.Windows.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class SetsTab(
    Configuration configuration,
    SettingsWindow settingsWindow,
    GlamourSelection glamourSelection,
    BardingCatalog bardingCatalog,
    PieceIcons pieceIcons,
    LargeText largeText)
{
    private readonly GlamourList glamourList = new();
    private readonly SearchBox searchBox = new("Search sets");

    public void Draw()
    {
        var sets = bardingCatalog.GetFullSets(configuration.SetSortOrder).Where(IsShown).Where(searchBox.Matches).ToArray();
        glamourList.Draw(DrawToolbar, sets, "No sets to show.", DrawSet);
    }

    private bool IsShown(BardingSet set)
    {
        if (!Chocobo.OwnsAllPieces(set) || configuration.HiddenSetIds.Contains(set.Id))
            return false;
        return !configuration.HideDisabledSets || IsWearable(set);
    }

    private bool IsWearable(BardingSet set) => bardingCatalog.FindReasonNotWearable(set) == null;

    private void DrawToolbar()
    {
        searchBox.Draw();
        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
            settingsWindow.OpenSets();
    }

    private void DrawSet(BardingSet set)
    {
        ImGui.BeginDisabled(!IsWearable(set));
        glamourList.DrawRow("name", () => largeText.Draw(set.Name));
        glamourList.DrawRow("pieces", () => pieceIcons.Draw(set, slot => ImGui.TextUnformatted(slot.ToString())));
        ImGui.EndDisabled();
        glamourList.DrawRow("buttons", () => DrawButtons(set));
    }

    private void DrawButtons(BardingSet set)
    {
        DrawSelectButton(set);
        ImGui.SameLine();
        DrawAddButton(set);
    }

    private void DrawSelectButton(BardingSet set)
    {
        var reasonNotToSelect = FindReasonNotToSelect(set);
        var tooltip = reasonNotToSelect ?? "Use this set and show it at the top of Glamour Plates";
        if (Buttons.DrawText("Apply Glamour", tooltip, reasonNotToSelect == null))
            glamourSelection.Select(set);
    }

    private string? FindReasonNotToSelect(BardingSet set) =>
        glamourSelection.IsCurrent(set)
            ? "Already chosen, at the top of Glamour Plates"
            : bardingCatalog.FindReasonNotWearable(set);

    private void DrawAddButton(BardingSet set)
    {
        var isAlreadyPlate = configuration.Plates.Exists(plate => plate.Name == set.Name && plate.HasSamePieces(set));
        var tooltip = isAlreadyPlate ? "Already in your glamour plates" : "Add this set to your glamour plates";
        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, tooltip, !isAlreadyPlate))
            AddAsPlate(set);
    }

    private void AddAsPlate(BardingSet set)
    {
        var plate = configuration.AddPlate(set, set.Name);
        if (glamourSelection.IsCurrent(set))
            glamourSelection.Select(plate);
    }
}
