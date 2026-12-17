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
            var isHidden = configuration.HiddenSetIds.Contains(set.Id) || (configuration.HideDisabledSets && IsGreyedOut(set));
            if (Chocobo.OwnsAllPieces(set) && !isHidden)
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

        var reasonNotWearable = bardingCatalog.FindReasonNotWearable(glamour);
        if (glamourSelection.IsCurrent(glamour))
        {
            Buttons.DrawDisabledText(SelectLabel, "Already chosen, at the top of Glamour Plates");
        }
        else if (reasonNotWearable != null)
        {
            Buttons.DrawDisabledText(SelectLabel, reasonNotWearable);
        }
        else if (Buttons.DrawText(SelectLabel, "Use this set and show it at the top of Glamour Plates"))
        {
            glamourSelection.Select(glamour);
        }

        ImGui.SameLine();
        var isAlreadyPlate = configuration.Plates.Exists(plate => plate.Name == glamour.Name && plate.HasSamePieces(glamour));
        if (isAlreadyPlate)
        {
            Buttons.DrawDisabledIcon(FontAwesomeIcon.Plus, "Already in your glamour plates");
        }
        else if (Buttons.DrawIcon(FontAwesomeIcon.Plus, "Add this set to your glamour plates"))
        {
            var newPlate = configuration.AddPlate(glamour, glamour.Name);
            if (glamourSelection.IsCurrent(glamour))
            {
                glamourSelection.Select(newPlate);
            }
        }

        CenteredRows.EndRow();
    }
}
