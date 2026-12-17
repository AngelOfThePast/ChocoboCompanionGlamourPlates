using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates;

public sealed class SettingsWindow : Window
{
    #region Fields

    private static readonly Vector2 SidebarSize = new(120, 420);
    private static readonly Vector2 PageSize = new(380, 420);

    private readonly SettingsPage platesPage;
    private readonly SettingsPage setsPage;
    private SettingsPage openPage;

    #endregion

    #region Constructors

    public SettingsWindow(Configuration configuration, BardingCatalog bardingCatalog) : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        platesPage = new PlatesSettingsPage(configuration);
        setsPage = new SetsSettingsPage(configuration, bardingCatalog);
        openPage = platesPage;
    }

    #endregion

    #region Methods

    public void OpenPlates()
    {
        openPage = platesPage;
        IsOpen = true;
    }

    public void OpenSets()
    {
        openPage = setsPage;
        IsOpen = true;
    }

    public override void Draw()
    {
        if (ImGui.BeginChild("sidebar", SidebarSize * ImGuiHelpers.GlobalScale, true))
        {
            DrawSidebarEntry(platesPage);
            DrawSidebarEntry(setsPage);
        }

        ImGui.EndChild();
        ImGui.SameLine();

        if (ImGui.BeginChild("page", PageSize * ImGuiHelpers.GlobalScale, true))
        {
            openPage.Draw();
        }

        ImGui.EndChild();
    }

    private void DrawSidebarEntry(SettingsPage page)
    {
        if (ImGui.Selectable(page.Title, page == openPage))
        {
            openPage = page;
        }
    }

    #endregion
}
