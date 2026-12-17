using System;
using System.Collections.Generic;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Bindings.ImGui;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class GlamourList
{
    private readonly CenteredRows centeredRows = new();
    private readonly ScrollArea scrollArea = new();

    public void Draw(Action drawToolbar, IReadOnlyList<BardingSet> glamours, string emptyMessage, Action<BardingSet> drawGlamour)
    {
        centeredRows.StartFrame();
        centeredRows.Draw("toolbar", drawToolbar);
        ImGui.Separator();
        scrollArea.Draw(centeredRows.WidestRow, () => DrawGlamours(glamours, emptyMessage, drawGlamour));
    }

    public void DrawRow(string id, Action drawContent) => centeredRows.Draw(id, drawContent);

    private void DrawGlamours(IReadOnlyList<BardingSet> glamours, string emptyMessage, Action<BardingSet> drawGlamour)
    {
        if (glamours.Count == 0)
        {
            DrawRow("message", () => ImGui.TextDisabled(emptyMessage));
            return;
        }

        foreach (var glamour in glamours)
        {
            if (glamour != glamours[0])
                ImGui.Separator();

            ImGui.PushID(glamour.Id.ToString());
            ImGui.Spacing();
            drawGlamour(glamour);
            ImGui.Spacing();
            ImGui.PopID();
        }
    }
}
