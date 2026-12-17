using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesSettingsPage(Configuration configuration) : SettingsPage
{
    #region Fields

    private const float NumberInputWidth = 50;

    private readonly PlateEditor PlateEditor = new(configuration);
    private Guid? EditedPlateId;
    private int EditedNumber;

    #endregion

    #region Properties

    public override string Title => "Glamour Plates";

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort plates", configuration.PlateSortOrder);
        if (chosenSortOrder != configuration.PlateSortOrder)
        {
            configuration.PlateSortOrder = chosenSortOrder;
            configuration.Save();
        }

        ImGui.Separator();
        ImGui.TextUnformatted("Your plates");
        ImGui.TextDisabled("Changing a number swaps the two plates.");
        foreach (var plate in configuration.Plates.OrderBy(p => p.Number)
                                                  .ToList())
        {
            ImGui.PushID(plate.Id.ToString());

            var number = plate.Number;
            if (plate.Id == this.EditedPlateId)
            {
                number = this.EditedNumber;
            }

            ImGui.SetNextItemWidth(NumberInputWidth * ImGuiHelpers.GlobalScale);
            if (ImGui.InputInt("##number", ref number, 0))
            {
                this.EditedPlateId = plate.Id;
                this.EditedNumber = number;
            }

            if (ImGui.IsItemDeactivated() &&
                plate.Id == this.EditedPlateId)
            {
                this.EditedPlateId = null;
                if (this.EditedNumber >= 1 &&
                    this.EditedNumber != plate.Number)
                {
                    configuration.SwapPlateNumber(plate, this.EditedNumber);
                }
            }

            ImGui.SameLine();
            this.PlateEditor.DrawRenameButton(plate);

            ImGui.SameLine();
            this.PlateEditor.DrawDeleteButton(plate);

            ImGui.SameLine();
            if (this.PlateEditor.IsRenaming(plate))
            {
                this.PlateEditor.DrawNameInput();
            }
            else
            {
                ImGui.TextUnformatted(plate.Name);
            }

            ImGui.PopID();
        }
    }

    #endregion
}
