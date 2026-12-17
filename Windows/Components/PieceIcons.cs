using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public sealed class PieceIcons(BardingCatalog bardingCatalog, ITextureProvider textureProvider)
{
    #region Fields

    private const float UnscaledIconSize = 55;

    #endregion

    #region Methods

    public void StartPiece(BardingSlot slot)
    {
        if (slot != BardingSlot.Head)
        {
            ImGui.SameLine();
        }

        ImGui.BeginGroup();

        var labelWidth = ImGui.CalcTextSize(slot.ToString()).X;
        var emptySpace = MathF.Max(0, GetIconSize() - labelWidth);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(emptySpace / 2));
    }

    public void EndPieceWithIcon(Outfit outfit, BardingSlot slot)
    {
        var barding = outfit.PieceFor(slot);
        var icon = bardingCatalog.IconOf(barding, slot);
        var size = new Vector2(GetIconSize());
        if (icon != 0)
        {
            var texture = textureProvider.GetFromGameIcon(new GameIconLookup(icon)).GetWrapOrEmpty();
            ImGui.Image(texture.Handle, size);
        }
        else
        {
            ImGui.Dummy(size);
            var borderColor = ImGui.GetColorU32(ImGuiCol.Border);
            ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), borderColor);
        }

        Tooltip.ShowOnHover(bardingCatalog.NameOf(barding));
        ImGui.EndGroup();
    }

    private static float GetIconSize()
    {
        return UnscaledIconSize * ImGuiHelpers.GlobalScale;
    }

    #endregion
}
