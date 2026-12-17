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

    public void DrawName(BardingSet plate, Action drawPlainName)
    {
        if (plate.Id == renamingPlateId)
            DrawNameInput(plate);
        else
            drawPlainName();
    }

    public void DrawRenameButton(BardingSet plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
            StartRenaming(plate);
    }

    public void DrawDeleteButton(BardingSet plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Trash, "Hold Ctrl and click to delete") && ImGui.GetIO().KeyCtrl)
            configuration.RemovePlate(plate);
    }

    private void DrawNameInput(BardingSet plate)
    {
        if (shouldFocusNameInput)
            ImGui.SetKeyboardFocusHere();
        shouldFocusNameInput = false;

        ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputText("##rename", ref renameText, MaxNameLength);
        if (ImGui.IsItemDeactivated())
            FinishRenaming(plate);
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
        var name = renameText.Trim();
        if (name.Length == 0 || name == plate.Name)
            return;

        configuration.RenamePlate(plate, name);
    }
}
