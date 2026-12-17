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
        return glamour == this.renamingPlate;
    }

    public void DrawNameInput()
    {
        if (this.renamingPlate == null)
        {
            return;
        }

        if (this.shouldFocusNameInput)
        {
            ImGui.SetKeyboardFocusHere();
            this.shouldFocusNameInput = false;
        }

        ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputText("##rename", ref this.renameText, MaxNameLength);
        if (!ImGui.IsItemDeactivated())
        {
            return;
        }

        var newName = this.renameText.Trim();
        if (newName.Length > 0)
        {
            this.renamingPlate.Name = newName;
            configuration.Save();
        }

        this.renamingPlate = null;
    }

    public void DrawRenameButton(GlamourPlate plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
        {
            this.renamingPlate = plate;
            this.renameText = plate.Name;
            this.shouldFocusNameInput = true;
        }
    }

    public void DrawDeleteButton(GlamourPlate plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.Trash, "Hold Ctrl and click to delete") &&
            ImGui.GetIO().KeyCtrl)
        {
            configuration.RemovePlate(plate);
        }
    }

    #endregion
}
