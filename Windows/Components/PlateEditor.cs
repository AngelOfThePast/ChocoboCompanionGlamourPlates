using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlateEditor(Configuration configuration)
{
    #region Fields

    private const int MaxNameLength = 40;
    private const float NameInputWidth = 200;

    private GlamourPlate? renamingPlate;
    private string renameText = string.Empty;
    private bool shouldFocusNameInput;

    #endregion

    #region Methods

    public bool IsRenaming(Glamour glamour)
    {
        return glamour == renamingPlate;
    }

    public void DrawNameInput()
    {
        if (renamingPlate == null)
        {
            return;
        }

        if (shouldFocusNameInput)
        {
            ImGui.SetKeyboardFocusHere();
            shouldFocusNameInput = false;
        }

        ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputText("##rename", ref renameText, MaxNameLength);
        if (!ImGui.IsItemDeactivated())
        {
            return;
        }

        var newName = renameText.Trim();
        if (newName.Length > 0)
        {
            renamingPlate.Name = newName;
            configuration.Save();
        }

        renamingPlate = null;
    }

    public void DrawRenameButton(GlamourPlate plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
        {
            renamingPlate = plate;
            renameText = plate.Name;
            shouldFocusNameInput = true;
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

    #endregion
}
