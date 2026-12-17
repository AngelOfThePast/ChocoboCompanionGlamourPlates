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

    public SettingsWindow(Configuration configuration, BardingCatalog barding_catalog) : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        this.platesPage = new PlatesSettingsPage(configuration);
        this.setsPage = new SetsSettingsPage(configuration, barding_catalog);
        this.openPage = this.platesPage;
    }

    #endregion

    #region Methods

    public void OpenPlates()
    {
        this.openPage = this.platesPage;
        this.IsOpen = true;
    }

    public void OpenSets()
    {
        this.openPage = this.setsPage;
        this.IsOpen = true;
    }

    public override void Draw()
    {
        if (ImGui.BeginChild("sidebar", SidebarSize * ImGuiHelpers.GlobalScale, true))
        {
            this.DrawSidebarEntry(this.platesPage);
            this.DrawSidebarEntry(this.setsPage);
        }

        ImGui.EndChild();
        ImGui.SameLine();

        if (ImGui.BeginChild("page", PageSize * ImGuiHelpers.GlobalScale, true))
        {
            this.openPage.Draw();
        }

        ImGui.EndChild();
    }

    private void DrawSidebarEntry(SettingsPage page)
    {
        if (ImGui.Selectable(page.Title, page == this.openPage))
        {
            this.openPage = page;
        }
    }

    #endregion
}
