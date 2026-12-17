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

    protected GlamourTab(PieceIcons piece_icons, LargeText large_text)
    {
        this.pieceIcons = piece_icons;
        this.largeText = large_text;
    }

    #endregion

    #region Methods

    public void Draw()
    {
        if (!ImGui.BeginTabItem(this.Title))
        {
            return;
        }

        this.CenteredRows.StartFrame();
        this.CenteredRows.StartRow("toolbar");
        this.SearchBox.Draw();
        ImGui.SameLine();
        this.DrawToolbarButtons();
        this.CenteredRows.EndRow();
        ImGui.Separator();

        if (this.scrollArea.Start(this.CenteredRows.WidestRow))
        {
            this.DrawGlamours();
        }

        this.scrollArea.End();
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
        this.largeText.Draw(glamour.Name);
    }

    protected virtual void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        ImGui.TextUnformatted(slot.ToString());
    }

    private void DrawGlamours()
    {
        var glamours = this.FindGlamours();
        if (glamours.Count == 0)
        {
            this.DrawMessage(this.EmptyMessage);
            return;
        }

        var matchingGlamours = glamours.Where(this.SearchBox.Matches)
                                       .ToList();
        if (matchingGlamours.Count == 0)
        {
            this.DrawMessage("Nothing matches your search.");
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
            ImGui.BeginDisabled(this.IsGreyedOut(glamour));

            this.CenteredRows.StartRow("name");
            this.DrawName(glamour);
            this.CenteredRows.EndRow();

            this.CenteredRows.StartRow("pieces");
            foreach (var slot in Enum.GetValues<BardingSlot>())
            {
                this.pieceIcons.StartPiece(slot);
                this.DrawPieceLabel(glamour, slot);
                this.pieceIcons.EndPieceWithIcon(glamour, slot);
            }

            this.CenteredRows.EndRow();

            ImGui.EndDisabled();
            this.DrawButtons(glamour);
            ImGui.Spacing();
            ImGui.PopID();
        }
    }

    private void DrawMessage(string message)
    {
        this.CenteredRows.StartRow("message");
        ImGui.TextDisabled(message);
        this.CenteredRows.EndRow();
    }

    #endregion
}
