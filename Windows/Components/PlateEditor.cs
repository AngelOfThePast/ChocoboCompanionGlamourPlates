using System;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class PlateEditor(Configuration configuration, IDalamudPluginInterface pluginInterface)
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
        if (ImGuiComponents.IconButton(FontAwesomeIcon.PencilAlt))
            StartRenaming(plate);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Rename this plate");
    }

    public void DrawDeleteButton(BardingSet plate)
    {
        if (ImGuiComponents.IconButton(FontAwesomeIcon.Trash) && ImGui.GetIO().KeyCtrl)
            Delete(plate);
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip("Hold Ctrl and click to delete");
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

        plate.Name = name;
        pluginInterface.SavePluginConfig(configuration);
    }

    private void Delete(BardingSet plate)
    {
        configuration.RemovePlate(plate);
        pluginInterface.SavePluginConfig(configuration);
    }
}
