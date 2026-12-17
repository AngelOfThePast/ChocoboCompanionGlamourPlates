using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsTab : GlamourTab
{
    #region Fields

    private readonly Configuration configuration;
    private readonly SettingsWindow settingsWindow;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;

    #endregion

    #region Properties

    protected override string Title => "Sets";

    protected override SearchBox SearchBox { get; } = new("Search sets");

    protected override string EmptyMessage => "No sets to show.";

    #endregion

    #region Constructors

    public SetsTab(Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, LargeText largeText) : base(pieceIcons, largeText)
    {
        this.configuration = configuration;
        this.settingsWindow = settingsWindow;
        this.glamourSelection = glamourSelection;
        this.bardingCatalog = bardingCatalog;
    }

    #endregion

    #region Methods

    protected override IReadOnlyList<Glamour> FindGlamours()
    {
        return bardingCatalog.GetFullSets(configuration.SetSortOrder)
                             .Where(s => Chocobo.OwnsAllPieces(s) &&
                                         !configuration.HiddenSetIds.Contains(s.Id) &&
                                         (!configuration.HideDisabledSets ||
                                          !IsGreyedOut(s)))
                             .ToList<Glamour>();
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
        if (configuration.Plates.Exists(p => p.Name == glamour.Name &&
                                             p.HasSamePieces(glamour)))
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

    #endregion
}
