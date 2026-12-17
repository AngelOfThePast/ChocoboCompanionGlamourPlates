using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

public sealed class SetsWindow : Window, IDisposable
{
    private const float NameFontSize = 24;

    private readonly GameWindow companionWindow;
    private readonly BardingList bardingList;
    private readonly Configuration configuration;
    private readonly IFontHandle nameFont;
    private readonly PlatesTab platesTab;
    private readonly OwnedBardingTab ownedBardingTab;

    public SetsWindow(GameWindow companionWindow, BardingList bardingList, Configuration configuration, SettingsWindow settingsWindow, GlamourSelection glamourSelection, BardingCatalog bardingCatalog, PieceIcons pieceIcons, IDalamudPluginInterface pluginInterface)
        : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
    {
        this.companionWindow = companionWindow;
        this.bardingList = bardingList;
        this.configuration = configuration;
        nameFont = pluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(
            font => font.OnPreBuild(toolkit => toolkit.AddDalamudDefaultFont(NameFontSize)));
        platesTab = new PlatesTab(configuration, settingsWindow, glamourSelection, bardingCatalog, pieceIcons, nameFont, pluginInterface);
        ownedBardingTab = new OwnedBardingTab(configuration, settingsWindow, bardingCatalog, glamourSelection, pieceIcons, nameFont, pluginInterface);
        IsOpen = true;
        ShowCloseButton = false;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
    }

    public void Dispose() => nameFont.Dispose();

    public override bool DrawConditions() => companionWindow.IsOpen && !bardingList.Window.IsOpen;

    public override void PreDraw() => ImGui.SetNextWindowPos(companionWindow.TopRight);

    public override void Draw()
    {
        if (configuration.Sets.Count > 0)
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

    private void DrawSetsTab() => DrawTab("Sets", ownedBardingTab.Draw);

    private static void DrawTab(string name, Action drawContent)
    {
        if (!ImGui.BeginTabItem(name))
            return;

        drawContent();
        ImGui.EndTabItem();
    }
}
