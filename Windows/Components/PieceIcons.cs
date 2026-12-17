using System;
using System.Numerics;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Utility;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class PieceIcons(BardingCatalog bardingCatalog, ITextureProvider textureProvider)
{
    private const float UnscaledIconSize = 55;

    public void StartPiece(BardingSlot slot)
    {
        if (slot != BardingSlot.Head)
        {
            ImGui.SameLine();
        }

        ImGui.BeginGroup();
        CenterLabelOverIcon(slot.ToString());
    }

    public void EndPieceWithIcon(Outfit outfit, BardingSlot slot)
    {
        var barding = outfit.PieceFor(slot);
        DrawIcon(bardingCatalog.IconOf(barding, slot));
        Tooltip.ShowOnHover(bardingCatalog.NameOf(barding));
        ImGui.EndGroup();
    }

    private static float GetIconSize()
    {
        return UnscaledIconSize * ImGuiHelpers.GlobalScale;
    }

    private static void CenterLabelOverIcon(string label)
    {
        var emptySpace = MathF.Max(0, GetIconSize() - ImGui.CalcTextSize(label).X);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(emptySpace / 2));
    }

    private void DrawIcon(uint icon)
    {
        var size = new Vector2(GetIconSize());
        if (icon == 0)
        {
            DrawEmptySlot(size);
            return;
        }

        var texture = textureProvider.GetFromGameIcon(new GameIconLookup(icon)).GetWrapOrEmpty();
        ImGui.Image(texture.Handle, size);
    }

    private static void DrawEmptySlot(Vector2 size)
    {
        ImGui.Dummy(size);
        var borderColor = ImGui.GetColorU32(ImGuiCol.Border);
        ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), borderColor);
    }
}
