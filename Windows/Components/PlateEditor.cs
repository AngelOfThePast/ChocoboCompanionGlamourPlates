using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class PlateEditor
{
    #region Fields

    private const int MaxNameLength = 40;
    private const float NameInputWidth = 200;

    private readonly Configuration SavedSettings;
    private GlamourPlate? RenamingPlate;
    private string RenameText = string.Empty;
    private bool ShouldFocusNameInput;

    #endregion

    #region Constructors

    public PlateEditor(Configuration saved_settings)
    {
        this.SavedSettings = saved_settings;
    }

    #endregion

    #region Methods

    public bool IsRenaming(Glamour glamour)
    {
        return glamour == this.RenamingPlate;
    }

    public void DrawNameInput()
    {
        if (this.RenamingPlate != null)
        {
            if (this.ShouldFocusNameInput)
            {
                ImGui.SetKeyboardFocusHere();
                this.ShouldFocusNameInput = false;
            }

            ImGui.SetNextItemWidth(NameInputWidth * ImGuiHelpers.GlobalScale);
            ImGui.InputText("##rename", ref this.RenameText, MaxNameLength);
            if (ImGui.IsItemDeactivated())
            {
                var newName = this.RenameText.Trim();
                if (newName.Length > 0)
                {
                    this.RenamingPlate.Name = newName;
                    this.SavedSettings.Save();
                }

                this.RenamingPlate = null;
            }
        }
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
            this.SavedSettings.RemovePlate(plate);
        }
    }

    #endregion
}
