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

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class SetsTab(Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, LargeText largeText)
{
    private const string SelectLabel = "Apply Glamour";

    private readonly CenteredRows centeredRows = new();
    private readonly ScrollArea scrollArea = new();
    private readonly SearchBox searchBox = new("Search sets");

    public void Draw()
    {
        centeredRows.StartFrame();
        DrawToolbar();
        ImGui.Separator();

        if (scrollArea.Start(centeredRows.WidestRow))
        {
            DrawSets();
        }

        scrollArea.End();
    }

    private void DrawToolbar()
    {
        centeredRows.StartRow("toolbar");
        searchBox.Draw();

        ImGui.SameLine();
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
        {
            settingsWindow.OpenSets();
        }

        centeredRows.EndRow();
    }

    private void DrawSets()
    {
        var sets = FindSets();
        if (sets.Count == 0)
        {
            DrawMessage("No sets to show.");
            return;
        }

        foreach (var set in sets)
        {
            if (set != sets[0])
            {
                ImGui.Separator();
            }

            DrawSet(set);
        }
    }

    private List<BardingSet> FindSets()
    {
        var sets = new List<BardingSet>();
        foreach (var set in bardingCatalog.GetFullSets(configuration.SetSortOrder))
        {
            if (Chocobo.OwnsAllPieces(set) && searchBox.Matches(set) && !IsHidden(set))
            {
                sets.Add(set);
            }
        }

        return sets;
    }

    private bool IsHidden(BardingSet set)
    {
        if (configuration.HiddenSetIds.Contains(set.Id))
        {
            return true;
        }

        return configuration.HideDisabledSets && !IsWearable(set);
    }

    private bool IsWearable(BardingSet set)
    {
        return bardingCatalog.FindReasonNotWearable(set) == null;
    }

    private void DrawMessage(string message)
    {
        centeredRows.StartRow("message");
        ImGui.TextDisabled(message);
        centeredRows.EndRow();
    }

    private void DrawSet(BardingSet set)
    {
        ImGui.PushID(set.Id.ToString());
        ImGui.Spacing();

        ImGui.BeginDisabled(!IsWearable(set));
        DrawName(set);
        DrawPieces(set);
        ImGui.EndDisabled();

        DrawButtons(set);

        ImGui.Spacing();
        ImGui.PopID();
    }

    private void DrawName(BardingSet set)
    {
        centeredRows.StartRow("name");
        largeText.Draw(set.Name);
        centeredRows.EndRow();
    }

    private void DrawPieces(BardingSet set)
    {
        centeredRows.StartRow("pieces");
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            pieceIcons.StartPiece(slot);
            ImGui.TextUnformatted(slot.ToString());
            pieceIcons.EndPieceWithIcon(set, slot);
        }

        centeredRows.EndRow();
    }

    private void DrawButtons(BardingSet set)
    {
        centeredRows.StartRow("buttons");
        DrawSelectButton(set);
        ImGui.SameLine();
        DrawAddButton(set);
        centeredRows.EndRow();
    }

    private void DrawSelectButton(BardingSet set)
    {
        if (glamourSelection.IsCurrent(set))
        {
            Buttons.DrawDisabledText(SelectLabel, "Already chosen, at the top of Glamour Plates");
            return;
        }

        var reasonNotWearable = bardingCatalog.FindReasonNotWearable(set);
        if (reasonNotWearable != null)
        {
            Buttons.DrawDisabledText(SelectLabel, reasonNotWearable);
            return;
        }

        if (Buttons.DrawText(SelectLabel, "Use this set and show it at the top of Glamour Plates"))
        {
            glamourSelection.Select(set);
        }
    }

    private void DrawAddButton(BardingSet set)
    {
        if (IsAlreadyPlate(set))
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
            return;
        }

        if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this set to your glamour plates"))
        {
            AddAsPlate(set);
        }
    }

    private bool IsAlreadyPlate(BardingSet set)
    {
        return configuration.Plates.Exists(plate => plate.Name == set.Name && plate.HasSamePieces(set));
    }

    private void AddAsPlate(BardingSet set)
    {
        var plate = configuration.AddPlate(set, set.Name);
        if (glamourSelection.IsCurrent(set))
        {
            glamourSelection.Select(plate);
        }
    }
}
