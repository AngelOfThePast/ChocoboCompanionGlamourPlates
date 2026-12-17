using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public sealed class PieceIcons
{
    #region Fields

    private const float UnscaledIconSize = 55;

    private readonly BardingCatalog Catalog;
    private readonly ITextureProvider TextureProvider;

    #endregion

    #region Constructors

    public PieceIcons(BardingCatalog catalog, ITextureProvider texture_provider)
    {
        this.Catalog = catalog;
        this.TextureProvider = texture_provider;
    }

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
        var icon = this.Catalog.IconOf(barding, slot);
        var size = new Vector2(GetIconSize());
        if (icon != 0)
        {
            ImGui.Image(this.TextureProvider.GetFromGameIcon(new GameIconLookup(icon)).GetWrapOrEmpty().Handle, size);
        }
        else
        {
            ImGui.Dummy(size);
            ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), ImGui.GetColorU32(ImGuiCol.Border));
        }

        Tooltip.ShowOnHover(this.Catalog.NameOf(barding));
        ImGui.EndGroup();
    }

    private static float GetIconSize()
    {
        return UnscaledIconSize * ImGuiHelpers.GlobalScale;
    }

    #endregion
}
