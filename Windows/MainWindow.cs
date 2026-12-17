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

    public override bool DrawConditions()
    {
        return companionWindow.IsOpen && !bardingList.Window.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(companionWindow.TopRight);
    }

    // ImGui keeps the tab order a tab bar started with, so each order gets its own tab bar.
    public override void Draw()
    {
        if (configuration.Plates.Count > 0)
        {
            DrawTabsWithPlatesFirst();
        }
        else
        {
            DrawTabsWithSetsFirst();
        }
    }

    private void DrawTabsWithPlatesFirst()
    {
        if (ImGui.BeginTabBar("platesFirst"))
        {
            DrawPlatesTab();
            DrawSetsTab();
            ImGui.EndTabBar();
        }
    }

    private void DrawTabsWithSetsFirst()
    {
        if (ImGui.BeginTabBar("setsFirst"))
        {
            DrawSetsTab();
            DrawPlatesTab();
            ImGui.EndTabBar();
        }
    }

    private void DrawPlatesTab()
    {
        if (ImGui.BeginTabItem("Glamour Plates"))
        {
            platesTab.Draw();
            ImGui.EndTabItem();
        }
    }

    private void DrawSetsTab()
    {
        if (ImGui.BeginTabItem("Sets"))
        {
            setsTab.Draw();
            ImGui.EndTabItem();
        }
    }
}
