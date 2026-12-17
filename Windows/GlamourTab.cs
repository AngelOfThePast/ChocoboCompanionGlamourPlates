using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public abstract class GlamourTab
{
    #region Fields

    protected const string SelectLabel = "Apply Glamour";

    private readonly ScrollArea ScrollingList = new();
    private readonly PieceIcons Icons;
    private readonly LargeText LargeFont;

    #endregion

    #region Properties

    protected abstract string Title { get; }

    protected abstract string EmptyMessage { get; }

    protected CenteredRows RowCentering { get; } = new();

    protected abstract SearchBox Search { get; }

    #endregion

    #region Constructors

    protected GlamourTab(PieceIcons icons, LargeText large_font)
    {
        this.Icons = icons;
        this.LargeFont = large_font;
    }

    #endregion

    #region Methods

    public void Draw()
    {
        if (ImGui.BeginTabItem(this.Title))
        {
            this.RowCentering.StartFrame();
            this.RowCentering.StartRow("toolbar");
            this.Search.Draw(SearchBox.UnscaledWidth * ImGuiHelpers.GlobalScale);
            ImGui.SameLine();
            this.DrawToolbarButtons();
            this.RowCentering.EndRow();
            ImGui.Separator();

            if (this.ScrollingList.Start(this.RowCentering.WidestRow))
            {
                this.DrawGlamours();
            }

            this.ScrollingList.End();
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
        this.LargeFont.Draw(glamour.Name);
    }

    protected virtual void DrawPieceLabel(Glamour glamour, BardingSlot slot)
    {
        ImGui.TextUnformatted(slot.ToString());
    }

    private void DrawGlamours()
    {
        var glamours = this.FindGlamours();
        var matchingGlamours = glamours.Where(this.Search.Matches)
                                       .ToList();
        if (matchingGlamours.Count == 0)
        {
            var message = "Nothing matches your search.";
            if (glamours.Count == 0)
            {
                message = this.EmptyMessage;
            }

            this.RowCentering.StartRow("message");
            ImGui.TextDisabled(message);
            this.RowCentering.EndRow();
        }
        else
        {
            foreach (var glamour in matchingGlamours)
            {
                if (glamour != matchingGlamours[0])
                {
                    ImGui.Separator();
                }

                ImGui.PushID(glamour.Id.ToString());
                ImGui.Spacing();
                ImGui.BeginDisabled(this.IsGreyedOut(glamour));

                this.RowCentering.StartRow("name");
                this.DrawName(glamour);
                this.RowCentering.EndRow();

                this.RowCentering.StartRow("pieces");
                foreach (var slot in Enum.GetValues<BardingSlot>())
                {
                    this.Icons.StartPiece(slot);
                    this.DrawPieceLabel(glamour, slot);
                    this.Icons.EndPieceWithIcon(glamour, slot);
                }

                this.RowCentering.EndRow();

                ImGui.EndDisabled();
                this.DrawButtons(glamour);
                ImGui.Spacing();
                ImGui.PopID();
            }
        }
    }

    #endregion
}
