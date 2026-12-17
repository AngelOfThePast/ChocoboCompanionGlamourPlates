using System;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class PlatesSettingsPage(Configuration configuration)
{
    private const float NumberInputWidth = 50;

    private readonly PlateEditor plateEditor = new(configuration);
    private Guid? editedPlateId;
    private int editedNumber;

    public void Draw()
    {
        SortOptions.Draw("Sort plates", configuration.PlateSortOrder, ChooseSortOrder);

        ImGui.Separator();
        ImGui.TextUnformatted("Your plates");
        ImGui.TextDisabled("Changing a number swaps the two plates.");
        foreach (var plate in configuration.Plates.OrderBy(plate => plate.Number).ToArray())
            DrawPlate(plate);
    }

    private void ChooseSortOrder(PlateSortOrder sortOrder)
    {
        configuration.PlateSortOrder = sortOrder;
        configuration.Save();
    }

    private void DrawPlate(BardingSet plate)
    {
        ImGui.PushID(plate.Id.ToString());
        var number = plate.Id == editedPlateId ? editedNumber : plate.Number;
        ImGui.SetNextItemWidth(NumberInputWidth * ImGuiHelpers.GlobalScale);
        if (ImGui.InputInt("##number", ref number, 0))
        {
            editedPlateId = plate.Id;
            editedNumber = number;
        }
        if (ImGui.IsItemDeactivated() && plate.Id == editedPlateId)
            FinishEditing(plate);

        ImGui.SameLine();
        plateEditor.DrawRenameButton(plate);
        ImGui.SameLine();
        plateEditor.DrawDeleteButton(plate);
        ImGui.SameLine();
        plateEditor.DrawName(plate, () => ImGui.TextUnformatted(plate.Name));
        ImGui.PopID();
    }

    private void FinishEditing(BardingSet plate)
    {
        editedPlateId = null;
        if (editedNumber < 1 || editedNumber == plate.Number)
            return;

        configuration.SwapPlateNumber(plate, editedNumber);
    }
}
