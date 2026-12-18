using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public abstract class OutfitTab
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

    protected OutfitTab(PieceIcons icons, LargeText large_font)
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
                this.DrawOutfits();
            }

            this.ScrollingList.End();
            ImGui.EndTabItem();
        }
    }

    protected abstract IReadOnlyList<Outfit> FindOutfits();

    protected abstract void DrawToolbarButtons();

    protected abstract void DrawButtons(Outfit outfit);

    protected virtual bool IsGreyedOut(Outfit outfit)
    {
        return false;
    }

    protected virtual void DrawName(Outfit outfit)
    {
        this.LargeFont.Draw(outfit.Name);
    }

    protected virtual void DrawPieceLabel(Outfit outfit, BardingSlot slot)
    {
        ImGui.TextUnformatted(slot.ToString());
    }

    private void DrawOutfits()
    {
        var outfits = this.FindOutfits();
        var matchingOutfits = outfits.Where(this.Search.Matches)
                                       .ToList();
        if (matchingOutfits.Count == 0)
        {
            var message = "Nothing matches your search.";
            if (outfits.Count == 0)
            {
                message = this.EmptyMessage;
            }

            this.RowCentering.StartRow("message");
            ImGui.TextDisabled(message);
            this.RowCentering.EndRow();
            return;
        }

        foreach (var outfit in matchingOutfits)
        {
            if (outfit != matchingOutfits[0])
            {
                ImGui.Separator();
            }

            ImGui.PushID(outfit.Id.ToString());
            ImGui.Spacing();
            ImGui.BeginDisabled(this.IsGreyedOut(outfit));

            this.RowCentering.StartRow("name");
            this.DrawName(outfit);
            this.RowCentering.EndRow();

            this.RowCentering.StartRow("pieces");
            foreach (var slot in Enum.GetValues<BardingSlot>())
            {
                this.Icons.StartPiece(slot);
                this.DrawPieceLabel(outfit, slot);
                this.Icons.EndPieceWithIcon(outfit, slot);
            }

            this.RowCentering.EndRow();

            ImGui.EndDisabled();
            this.DrawButtons(outfit);
            ImGui.Spacing();
            ImGui.PopID();
        }
    }

    #endregion
}
