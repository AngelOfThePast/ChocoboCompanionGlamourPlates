using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlateEditor(Configuration configuration)
{
    #region Fields

    private const int MaxNameLength = 40;
    private const float NameInputWidth = 200;

    private GlamourPlate? RenamingPlate;
    private string RenameText = string.Empty;
    private bool ShouldFocusNameInput;

    #endregion

    #region Methods

    public bool IsRenaming(Glamour glamour)
    {
        return glamour == this.RenamingPlate;
    }

    public void DrawNameInput()
    {
        if (this.RenamingPlate == null)
        {
            return;
        }

        if (this.ShouldFocusNameInput)
        {
            ImGui.SetKeyboardFocusHere();
            this.ShouldFocusNameInput = false;
        }

        ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
        ImGui.InputText("##rename", ref this.RenameText, MaxNameLength);
        if (!ImGui.IsItemDeactivated())
        {
            return;
        }

        var newName = this.RenameText.Trim();
        if (newName.Length > 0)
        {
            this.RenamingPlate.Name = newName;
            configuration.Save();
        }

        this.RenamingPlate = null;
    }

    public void DrawRenameButton(GlamourPlate plate)
    {
        if (Buttons.DrawIcon(FontAwesomeIcon.PencilAlt, "Rename this plate"))
        {
            this.RenamingPlate = plate;
            this.RenameText = plate.Name;
            this.ShouldFocusNameInput = true;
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
