using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesSettingsPage : SettingsPageBase
{
    #region Fields

    private const float NumberInputWidth = 50;

    private readonly Configuration SavedSettings;
    private readonly PlateEditor Editor;
    private Guid? EditedPlateId;
    private int EditedNumber;

    #endregion

    #region Properties

    public override string Title => "Glamour Plates";

    #endregion

    #region Constructors

    public PlatesSettingsPage(Configuration saved_settings)
    {
        this.SavedSettings = saved_settings;
        this.Editor = new PlateEditor(saved_settings);
    }

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort plates", this.SavedSettings.PlateOrder);
        if (chosenSortOrder != this.SavedSettings.PlateOrder)
        {
            this.SavedSettings.PlateOrder = chosenSortOrder;
            this.SavedSettings.Save();
        }

        ImGui.Separator();
        ImGui.TextUnformatted("Your plates");
        ImGui.TextDisabled("Changing a number swaps the two plates.");
        foreach (var plate in this.SavedSettings.Plates.OrderBy(p => p.Number)
                                                       .ToList())
        {
            ImGui.PushID(plate.Id.ToString());

            var plateNumber = plate.Number;
            if (plate.Id == this.EditedPlateId)
            {
                plateNumber = this.EditedNumber;
            }

            ImGui.SetNextItemWidth(NumberInputWidth * ImGuiHelpers.GlobalScale);
            if (ImGui.InputInt("##number", ref plateNumber, 0))
            {
                this.EditedPlateId = plate.Id;
                this.EditedNumber = plateNumber;
            }

            if (ImGui.IsItemDeactivated() &&
                plate.Id == this.EditedPlateId)
            {
                this.EditedPlateId = null;
                if (this.EditedNumber >= 1 &&
                    this.EditedNumber != plate.Number)
                {
                    this.SavedSettings.SwapPlateNumber(plate, this.EditedNumber);
                }
            }

            ImGui.SameLine();
            this.Editor.DrawRenameButton(plate);

            ImGui.SameLine();
            this.Editor.DrawDeleteButton(plate);

            ImGui.SameLine();
            if (this.Editor.IsRenaming(plate))
            {
                this.Editor.DrawNameInput();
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
