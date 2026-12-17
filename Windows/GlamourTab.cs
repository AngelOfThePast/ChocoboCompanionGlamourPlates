using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Windows.Components;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows;

public abstract class GlamourTab
{
    protected const string SelectLabel = "Apply Glamour";

    private readonly ScrollArea scrollArea = new();
    private readonly PieceIcons pieceIcons;
    private readonly LargeText largeText;

    protected GlamourTab(PieceIcons pieceIcons, LargeText largeText)
    {
        this.pieceIcons = pieceIcons;
        this.largeText = largeText;
    }

    protected abstract string Title { get; }

    protected abstract string EmptyMessage { get; }

    protected CenteredRows CenteredRows { get; } = new();

    protected abstract SearchBox SearchBox { get; }

    public void Draw()
    {
        if (ImGui.BeginTabItem(Title))
        {
            DrawContent();
            ImGui.EndTabItem();
        }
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

    private void DrawContent()
    {
        CenteredRows.StartFrame();
        DrawToolbar();
        ImGui.Separator();

        if (scrollArea.Start(CenteredRows.WidestRow))
        {
            DrawGlamours();
        }

        scrollArea.End();
    }

    private void DrawToolbar()
    {
        CenteredRows.StartRow("toolbar");
        SearchBox.Draw();
        ImGui.SameLine();
        DrawToolbarButtons();
        CenteredRows.EndRow();
    }

    private void DrawGlamours()
    {
        var glamours = FindGlamours();
        if (glamours.Count == 0)
        {
            DrawMessage(EmptyMessage);
            return;
        }

        var matchingGlamours = glamours.Where(SearchBox.Matches).ToList();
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

            DrawGlamour(glamour);
        }
    }

    private void DrawMessage(string message)
    {
        CenteredRows.StartRow("message");
        ImGui.TextDisabled(message);
        CenteredRows.EndRow();
    }

    private void DrawGlamour(Glamour glamour)
    {
        ImGui.PushID(glamour.Id.ToString());
        ImGui.Spacing();

        ImGui.BeginDisabled(IsGreyedOut(glamour));
        CenteredRows.StartRow("name");
        DrawName(glamour);
        CenteredRows.EndRow();
        DrawPieces(glamour);
        ImGui.EndDisabled();

        DrawButtons(glamour);

        ImGui.Spacing();
        ImGui.PopID();
    }

    private void DrawPieces(Glamour glamour)
    {
        CenteredRows.StartRow("pieces");
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            pieceIcons.StartPiece(slot);
            DrawPieceLabel(glamour, slot);
            pieceIcons.EndPieceWithIcon(glamour, slot);
        }

        CenteredRows.EndRow();
    }
}
