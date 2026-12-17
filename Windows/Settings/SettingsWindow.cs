using System.Numerics;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class SettingsWindow : Window
{
    private static readonly Vector2 SidebarSize = new(120, 420);
    private static readonly Vector2 PageSize = new(380, 420);

    private readonly PlatesSettingsPage platesPage;
    private readonly SetsSettingsPage setsPage;
    private SettingsPage openPage = SettingsPage.Plates;

    public SettingsWindow(Configuration configuration, BardingCatalog bardingCatalog)
        : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        platesPage = new PlatesSettingsPage(configuration);
        setsPage = new SetsSettingsPage(configuration, bardingCatalog);
    }

    private enum SettingsPage
    {
        Plates,
        Sets,
    }

    public void OpenPlates()
    {
        openPage = SettingsPage.Plates;
        IsOpen = true;
    }

    public void OpenSets()
    {
        openPage = SettingsPage.Sets;
        IsOpen = true;
    }

    public override void Draw()
    {
        if (ImGui.BeginChild("sidebar", SidebarSize * ImGuiHelpers.GlobalScale, true))
        {
            DrawSidebarEntry("Glamour Plates", SettingsPage.Plates);
            DrawSidebarEntry("Sets", SettingsPage.Sets);
        }

        ImGui.EndChild();
        ImGui.SameLine();

        if (ImGui.BeginChild("page", PageSize * ImGuiHelpers.GlobalScale, true))
        {
            DrawOpenPage();
        }

        ImGui.EndChild();
    }

    private void DrawSidebarEntry(string name, SettingsPage page)
    {
        if (ImGui.Selectable(name, openPage == page))
        {
            openPage = page;
        }
    }

    private void DrawOpenPage()
    {
        if (openPage == SettingsPage.Plates)
        {
            platesPage.Draw();
        }
        else
        {
            setsPage.Draw();
        }
    }
}
