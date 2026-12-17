using System;
using System.Linq;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlatesSettingsPage : SettingsPage
{
    #region Fields

    private const float NumberInputWidth = 50;

    private readonly Configuration Configuration;
    private readonly PlateEditor PlateEditor;
    private Guid? EditedPlateId;
    private int EditedNumber;

    #endregion

    #region Properties

    public override string Title => "Glamour Plates";

    #endregion

    #region Constructors

    public PlatesSettingsPage(Configuration configuration)
    {
        this.Configuration = configuration;
        this.PlateEditor = new PlateEditor(configuration);
    }

    #endregion

    #region Methods

    public override void Draw()
    {
        var chosenSortOrder = SortOptions.Draw("Sort plates", this.Configuration.PlateSortOrder);
        if (chosenSortOrder != this.Configuration.PlateSortOrder)
        {
            this.Configuration.PlateSortOrder = chosenSortOrder;
            this.Configuration.Save();
        }

        ImGui.Separator();
        ImGui.TextUnformatted("Your plates");
        ImGui.TextDisabled("Changing a number swaps the two plates.");
        foreach (var plate in this.Configuration.Plates.OrderBy(p => p.Number)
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
                    this.Configuration.SwapPlateNumber(plate, this.EditedNumber);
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
