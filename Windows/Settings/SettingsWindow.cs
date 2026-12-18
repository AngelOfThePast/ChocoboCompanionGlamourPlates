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

    private readonly SettingsPageBase PlatesPage;
    private readonly SettingsPageBase BardingSetsPage;
    private SettingsPageBase OpenPage;

    #endregion

    #region Constructors

    public SettingsWindow(Configuration saved_settings, BardingCatalog catalog) : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        this.PlatesPage = new PlatesSettingsPage(saved_settings);
        this.BardingSetsPage = new BardingSetsSettingsPage(saved_settings, catalog);
        this.OpenPage = this.PlatesPage;
    }

    #endregion

    #region Methods

    public void OpenPlates()
    {
        this.OpenPage = this.PlatesPage;
        this.IsOpen = true;
    }

    public void OpenBardingSets()
    {
        this.OpenPage = this.BardingSetsPage;
        this.IsOpen = true;
    }

    public override void Draw()
    {
        if (ImGui.BeginChild("sidebar", SidebarSize * ImGuiHelpers.GlobalScale, true))
        {
            foreach (var page in new[] { this.PlatesPage, this.BardingSetsPage })
            {
                if (ImGui.Selectable(page.Title, page == this.OpenPage))
                {
                    this.OpenPage = page;
                }
            }
        }

        ImGui.EndChild();
        ImGui.SameLine();

        if (ImGui.BeginChild("page", PageSize * ImGuiHelpers.GlobalScale, true))
        {
            this.OpenPage.Draw();
        }

        ImGui.EndChild();
    }

    #endregion
}
