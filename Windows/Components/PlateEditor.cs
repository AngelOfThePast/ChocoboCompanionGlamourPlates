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

    private GlamourPlate? renamingPlate;
    private string renameText = string.Empty;
    private bool shouldFocusNameInput;

    public bool IsRenaming(Glamour glamour)
    {
        return glamour == renamingPlate;
    }

    public void DrawNameInput()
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
            FinishRenaming();
        }
    }

    public void DrawRenameButton(GlamourPlate plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
        {
            StartRenaming(plate);
        }
    }

    public void DrawDeleteButton(GlamourPlate plate)
    {
        var isClicked = Buttons.DrawIcon(FontAwesomeIcon.Trash, "Hold Ctrl and click to delete");
        if (isClicked && ImGui.GetIO().KeyCtrl)
        {
            configuration.RemovePlate(plate);
        }
    }

    private void StartRenaming(GlamourPlate plate)
    {
        renamingPlate = plate;
        renameText = plate.Name;
        shouldFocusNameInput = true;
    }

    private void FinishRenaming()
    {
        var plate = renamingPlate;
        renamingPlate = null;
        var newName = renameText.Trim();
        if (plate == null || newName.Length == 0 || newName == plate.Name)
        {
            return;
        }

        configuration.RenamePlate(plate, newName);
    }
}
