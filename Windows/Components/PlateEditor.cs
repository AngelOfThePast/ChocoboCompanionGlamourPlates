using System;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class PlateEditor(Configuration configuration)
{
    private const int MaxNameLength = 40;
    private const float NameInputWidth = 200;

    private Guid? renamingPlateId;
    private string renameText = string.Empty;
    private bool shouldFocusNameInput;

    public bool IsRenaming(BardingSet plate)
    {
        return plate.Id == renamingPlateId;
    }

    public void DrawNameInput(BardingSet plate)
    {
        if (shouldFocusNameInput)
        {
            ImGui.SetKeyboardFocusHere();
            shouldFocusNameInput = false;
        }

        ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputText("##rename", ref renameText, MaxNameLength);
        if (ImGui.IsItemDeactivated())
        {
            FinishRenaming(plate);
        }
    }

    public void DrawRenameButton(BardingSet plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
        {
            StartRenaming(plate);
        }
    }

    public void DrawDeleteButton(BardingSet plate)
    {
        var isClicked = Buttons.DrawIcon(FontAwesomeIcon.Trash, "Hold Ctrl and click to delete");
        if (isClicked && ImGui.GetIO().KeyCtrl)
        {
            configuration.RemovePlate(plate);
        }
    }

    private void StartRenaming(BardingSet plate)
    {
        renamingPlateId = plate.Id;
        renameText = plate.Name;
        shouldFocusNameInput = true;
    }

    private void FinishRenaming(BardingSet plate)
    {
        renamingPlateId = null;
        var newName = renameText.Trim();
        if (newName.Length == 0 || newName == plate.Name)
        {
            return;
        }

        configuration.RenamePlate(plate, newName);
    }
}
