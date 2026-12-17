using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public sealed class PieceIcons(BardingCatalog barding_catalog, ITextureProvider texture_provider)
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
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(MathF.Max(0, GetIconSize() - ImGui.CalcTextSize(slot.ToString()).X) / 2));
    }

    public void EndPieceWithIcon(Outfit outfit, BardingSlot slot)
    {
        var barding = outfit.PieceFor(slot);
        var icon = barding_catalog.IconOf(barding, slot);
        var size = new Vector2(GetIconSize());
        if (icon != 0)
        {
            ImGui.Image(texture_provider.GetFromGameIcon(new GameIconLookup(icon)).GetWrapOrEmpty().Handle, size);
        }
        else
        {
            ImGui.Dummy(size);
            ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), ImGui.GetColorU32(ImGuiCol.Border));
        }

        Tooltip.ShowOnHover(barding_catalog.NameOf(barding));
        ImGui.EndGroup();
    }

    private static float GetIconSize()
    {
        return UnscaledIconSize * ImGuiHelpers.GlobalScale;
    }

    #endregion
}
