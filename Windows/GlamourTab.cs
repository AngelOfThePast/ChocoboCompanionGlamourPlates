using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates;

public abstract class GlamourTab
{
    #region Fields

    protected const string SelectLabel = "Apply Glamour";

    private readonly ScrollArea scrollArea = new();
    private readonly PieceIcons pieceIcons;
    private readonly LargeText largeText;

    #endregion

    #region Properties

    protected abstract string Title { get; }

    protected abstract string EmptyMessage { get; }

    protected CenteredRows CenteredRows { get; } = new();

    protected abstract SearchBox SearchBox { get; }

    #endregion

    #region Constructors

    protected GlamourTab(PieceIcons pieceIcons, LargeText largeText)
    {
        this.pieceIcons = pieceIcons;
        this.largeText = largeText;
    }

    #endregion

    #region Methods

    public void Draw()
    {
        if (!ImGui.BeginTabItem(Title))
        {
            return;
        }

        CenteredRows.StartFrame();
        CenteredRows.StartRow("toolbar");
        SearchBox.Draw();
        ImGui.SameLine();
        DrawToolbarButtons();
        CenteredRows.EndRow();
        ImGui.Separator();

        if (scrollArea.Start(CenteredRows.WidestRow))
        {
            DrawGlamours();
        }

        scrollArea.End();
        ImGui.EndTabItem();
    }

    protected abstract IReadOnlyList<Glamour> FindGlamours();

    protected abstract void DrawToolbarButtons();

    protected abstract void DrawButtons(Glamour glamour);

    protected virtual bool IsGreyedOut(Glamour glamour)
    {
        return false;
    }

    protected virtual void DrawName(Glamour glamour)
    {
        largeText.Draw(glamour.Name);
    }

    protected virtual void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        ImGui.TextUnformatted(slot.ToString());
    }

    private void DrawGlamours()
    {
        var glamours = FindGlamours();
        if (glamours.Count == 0)
        {
            DrawMessage(EmptyMessage);
            return;
        }

        var matchingGlamours = glamours.Where(SearchBox.Matches)
                                       .ToList();
        if (matchingGlamours.Count == 0)
        {
            DrawMessage("Nothing matches your search.");
            return;
        }

        foreach (var glamour in matchingGlamours)
        {
            if (glamour != matchingGlamours[0])
            {
                ImGui.Separator();
            }

            ImGui.PushID(glamour.Id.ToString());
            ImGui.Spacing();
            ImGui.BeginDisabled(IsGreyedOut(glamour));

            CenteredRows.StartRow("name");
            DrawName(glamour);
            CenteredRows.EndRow();

            CenteredRows.StartRow("pieces");
            foreach (var slot in Enum.GetValues<BardingSlot>())
            {
                pieceIcons.StartPiece(slot);
                DrawPieceLabel(glamour, slot);
                pieceIcons.EndPieceWithIcon(glamour, slot);
            }

            CenteredRows.EndRow();

            ImGui.EndDisabled();
            DrawButtons(glamour);
            ImGui.Spacing();
            ImGui.PopID();
        }
    }

    private void DrawMessage(string message)
    {
        CenteredRows.StartRow("message");
        ImGui.TextDisabled(message);
        CenteredRows.EndRow();
    }

    #endregion
}
