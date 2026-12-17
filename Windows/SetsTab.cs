using System.Collections.Generic;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using ChocoboCompanionGlamourPlates.Windows.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class SetsTab : GlamourTab
{
    private readonly Configuration configuration;
    private readonly SettingsWindow settingsWindow;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;

    public SetsTab(Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, LargeText largeText) : base(pieceIcons, largeText)
    {
        this.configuration = configuration;
        this.settingsWindow = settingsWindow;
        this.glamourSelection = glamourSelection;
        this.bardingCatalog = bardingCatalog;
    }

    protected override string Title => "Sets";

    protected override SearchBox SearchBox { get; } = new("Search sets");

    protected override string EmptyMessage => "No sets to show.";

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        var sets = new List<Glamour>();
        foreach (var set in bardingCatalog.GetFullSets(configuration.SetSortOrder))
        {
            if (Chocobo.OwnsAllPieces(set) && !IsHidden(set))
            {
                sets.Add(set);
            }
        }

        return sets;
    }

    protected override void DrawToolbarButtons()
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Cog, "Sort or hide sets"))
        {
            settingsWindow.OpenSets();
        }
    }

    protected override bool IsGreyedOut(Glamour glamour)
    {
        return bardingCatalog.FindReasonNotWearable(glamour) != null;
    }

    protected override void DrawButtons(Glamour glamour)
    {
        CenteredRows.StartRow("buttons");
        DrawSelectButton(glamour);
        ImGui.SameLine();
        DrawAddButton(glamour);
        CenteredRows.EndRow();
    }

    private bool IsHidden(BardingSet set)
    {
        if (configuration.HiddenSetIds.Contains(set.Id))
        {
            return true;
        }

        return configuration.HideDisabledSets && IsGreyedOut(set);
    }

    private void DrawSelectButton(Glamour set)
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

    private void DrawAddButton(Glamour set)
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

    private bool IsAlreadyPlate(Glamour set)
    {
        return configuration.Plates.Exists(plate => plate.Name == set.Name && plate.HasSamePieces(set));
    }

    private void AddAsPlate(Glamour set)
    {
        var plate = configuration.AddPlate(set, set.Name);
        if (glamourSelection.IsCurrent(set))
        {
            glamourSelection.Select(plate);
        }
    }
}
