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

    private readonly SettingsPage PlatesPage;
    private readonly SettingsPage SetsPage;
    private SettingsPage OpenPage;

    #endregion

    #region Constructors

    public SettingsWindow(Configuration configuration, BardingCatalog barding_catalog) : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        this.PlatesPage = new PlatesSettingsPage(configuration);
        this.SetsPage = new SetsSettingsPage(configuration, barding_catalog);
        this.OpenPage = this.PlatesPage;
    }

    #endregion

    #region Methods

    public void OpenPlates()
    {
        this.OpenPage = this.PlatesPage;
        this.IsOpen = true;
    }

    public void OpenSets()
    {
        this.OpenPage = this.SetsPage;
        this.IsOpen = true;
    }

    public override void Draw()
    {
        if (ImGui.BeginChild("sidebar", SidebarSize * ImGuiHelpers.GlobalScale, true))
        {
            this.DrawSidebarEntry(this.PlatesPage);
            this.DrawSidebarEntry(this.SetsPage);
        }

        ImGui.EndChild();
        ImGui.SameLine();

        if (ImGui.BeginChild("page", PageSize * ImGuiHelpers.GlobalScale, true))
        {
            this.OpenPage.Draw();
        }

        ImGui.EndChild();
    }

    private void DrawSidebarEntry(SettingsPage page)
    {
        if (ImGui.Selectable(page.Title, page == this.OpenPage))
        {
            this.OpenPage = page;
        }
    }

    #endregion
}
