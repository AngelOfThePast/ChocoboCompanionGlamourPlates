using System;
using System.Numerics;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows.Settings;

public sealed class SettingsWindow : Window
{
    private static readonly Vector2 SidebarSize = new(120, 420);
    private static readonly Vector2 PageSize = new(380, 420);

    private readonly PlatesSettingsPage platesPage;
    private readonly SetsSettingsPage setsPage;
    private SettingsPage openPage = SettingsPage.Plates;

    public SettingsWindow(Configuration configuration, BardingCatalog bardingCatalog, IDalamudPluginInterface pluginInterface)
        : base("Chocobo Glamour Plate Settings", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        platesPage = new PlatesSettingsPage(configuration, pluginInterface);
        setsPage = new SetsSettingsPage(configuration, bardingCatalog, pluginInterface);
    }

    private enum SettingsPage
    {
        Plates,
        Sets,
    }

    public void OpenPlates() => Open(SettingsPage.Plates);

    public void OpenSets() => Open(SettingsPage.Sets);

    public override void Draw()
    {
        DrawChild("sidebar", SidebarSize, DrawSidebar);
        ImGui.SameLine();
        DrawChild("page", PageSize, DrawOpenPage);
    }

    private void Open(SettingsPage page)
    {
        openPage = page;
        IsOpen = true;
    }

    private static void DrawChild(string id, Vector2 size, Action drawContent)
    {
        if (ImGui.BeginChild(id, size * ImGuiHelpers.GlobalScale, true))
            drawContent();
        ImGui.EndChild();
    }

    private void DrawSidebar()
    {
        DrawSidebarEntry("Glamour Plates", SettingsPage.Plates);
        DrawSidebarEntry("Sets", SettingsPage.Sets);
    }

    private void DrawSidebarEntry(string name, SettingsPage page)
    {
        if (ImGui.Selectable(name, openPage == page))
            openPage = page;
    }

    private void DrawOpenPage()
    {
        if (openPage == SettingsPage.Plates)
            platesPage.Draw();
        else
            setsPage.Draw();
    }
}
