using System;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows.Components;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class PlatesSettingsPage(Configuration configuration) : SettingsPage
{
    private const float NumberInputWidth = 50;

    private readonly PlateEditor plateEditor = new(configuration);
    private Guid? editedPlateId;
    private int editedNumber;

    public override string Title => "Glamour Plates";

    public override void Draw()
    {
        DrawSortOptions();
        ImGui.Separator();

        ImGui.TextUnformatted("Your plates");
        ImGui.TextDisabled("Changing a number swaps the two plates.");
        foreach (var plate in configuration.Plates.OrderBy(plate => plate.Number).ToList())
        {
            DrawPlate(plate);
        }
    }

    private void DrawSortOptions()
    {
        var chosenSortOrder = SortOptions.Draw("Sort plates", configuration.PlateSortOrder);
        if (chosenSortOrder != configuration.PlateSortOrder)
        {
            configuration.PlateSortOrder = chosenSortOrder;
            configuration.Save();
        }
    }

    private void DrawPlate(GlamourPlate plate)
    {
        ImGui.PushID(plate.Id.ToString());
        DrawNumberInput(plate);

        ImGui.SameLine();
        plateEditor.DrawRenameButton(plate);

        ImGui.SameLine();
        plateEditor.DrawDeleteButton(plate);

        ImGui.SameLine();
        if (plateEditor.IsRenaming(plate))
        {
            plateEditor.DrawNameInput();
        }
        else
        {
            ImGui.TextUnformatted(plate.Name);
        }

        ImGui.PopID();
    }

    private void DrawNumberInput(GlamourPlate plate)
    {
        var number = plate.Number;
        if (plate.Id == editedPlateId)
        {
            number = editedNumber;
        }

        ImGui.SetNextItemWidth(NumberInputWidth * ImGuiHelpers.GlobalScale);
        if (ImGui.InputInt("##number", ref number, 0))
        {
            editedPlateId = plate.Id;
            editedNumber = number;
        }

        if (ImGui.IsItemDeactivated() && plate.Id == editedPlateId)
        {
            FinishEditingNumber(plate);
        }
    }

    private void FinishEditingNumber(GlamourPlate plate)
    {
        editedPlateId = null;
        if (editedNumber < 1 || editedNumber == plate.Number)
        {
            return;
        }

        configuration.SwapPlateNumber(plate, editedNumber);
    }
}
