using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesSettingsPage(Configuration configuration) : SettingsPage
{
    #region Fields

    private const float NumberInputWidth = 50;

    private readonly PlateEditor plateEditor = new(configuration);
    private Guid? editedPlateId;
    private int editedNumber;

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
            if (plate.Id == this.editedPlateId)
            {
                number = this.editedNumber;
            }

            ImGui.SetNextItemWidth(NumberInputWidth * ImGuiHelpers.GlobalScale);
            if (ImGui.InputInt("##number", ref number, 0))
            {
                this.editedPlateId = plate.Id;
                this.editedNumber = number;
            }

            if (ImGui.IsItemDeactivated() &&
                plate.Id == this.editedPlateId)
            {
                this.editedPlateId = null;
                if (this.editedNumber >= 1 &&
                    this.editedNumber != plate.Number)
                {
                    configuration.SwapPlateNumber(plate, this.editedNumber);
                }
            }

            ImGui.SameLine();
            this.plateEditor.DrawRenameButton(plate);

            ImGui.SameLine();
            this.plateEditor.DrawDeleteButton(plate);

            ImGui.SameLine();
            if (this.plateEditor.IsRenaming(plate))
            {
                this.plateEditor.DrawNameInput();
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
