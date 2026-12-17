using System;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class MainWindow : Window
{
    private readonly GameWindow companionWindow;
    private readonly BardingList bardingList;
    private readonly Configuration configuration;
    private readonly PlatesTab platesTab;
    private readonly SetsTab setsTab;

    public MainWindow(GameWindow companionWindow, BardingList bardingList, Configuration configuration, PlatesTab platesTab, SetsTab setsTab)
        : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
    {
        this.companionWindow = companionWindow;
        this.bardingList = bardingList;
        this.configuration = configuration;
        this.platesTab = platesTab;
        this.setsTab = setsTab;
        IsOpen = true;
        ShowCloseButton = false;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
    }

    public override bool DrawConditions() => companionWindow.IsOpen && !bardingList.Window.IsOpen;

    public override void PreDraw() => ImGui.SetNextWindowPos(companionWindow.TopRight);

    public override void Draw()
    {
        if (configuration.Plates.Count > 0)
            DrawTabs("platesFirst", DrawPlatesTab, DrawSetsTab);
        else
            DrawTabs("setsFirst", DrawSetsTab, DrawPlatesTab);
    }

    // ImGui keeps the tab order a tab bar started with, so each order gets its own tab bar.
    private static void DrawTabs(string id, Action drawFirstTab, Action drawSecondTab)
    {
        if (!ImGui.BeginTabBar(id))
            return;

        drawFirstTab();
        drawSecondTab();
        ImGui.EndTabBar();
    }

    private void DrawPlatesTab() => DrawTab("Glamour Plates", platesTab.Draw);

    private void DrawSetsTab() => DrawTab("Sets", setsTab.Draw);

    private static void DrawTab(string name, Action drawContent)
    {
        if (!ImGui.BeginTabItem(name))
            return;

        drawContent();
        ImGui.EndTabItem();
    }
}
