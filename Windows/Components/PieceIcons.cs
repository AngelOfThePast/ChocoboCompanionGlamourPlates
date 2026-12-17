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

    private static float IconSize => UnscaledIconSize * ImGuiHelpers.GlobalScale;

    public void Draw(BardingSet set, Action<BardingSlot> drawLabel)
    {
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            if (slot != BardingSlot.Head)
                ImGui.SameLine();

            ImGui.BeginGroup();
            CenterOverIcon(slot.ToString());
            drawLabel(slot);
            DrawIcon(bardingCatalog.IconOf(set.PieceFor(slot), slot));
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip(bardingCatalog.NameOf(set.PieceFor(slot)));
            ImGui.EndGroup();
        }
    }

    private static void CenterOverIcon(string label)
    {
        var emptySpace = IconSize - ImGui.CalcTextSize(label).X;
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Floor(MathF.Max(0, emptySpace / 2)));
    }

    private void DrawIcon(uint icon)
    {
        var size = new Vector2(IconSize);
        if (icon == 0)
            DrawEmptySlot(size);
        else
            ImGui.Image(textureProvider.GetFromGameIcon(new GameIconLookup(icon)).GetWrapOrEmpty().Handle, size);
    }

    private static void DrawEmptySlot(Vector2 size)
    {
        ImGui.Dummy(size);
        ImGui.GetWindowDrawList().AddRect(ImGui.GetItemRectMin(), ImGui.GetItemRectMax(), ImGui.GetColorU32(ImGuiCol.Border));
    }
}
