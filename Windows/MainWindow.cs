using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates;

public sealed class MainWindow : Window
{
    #region Fields

    private readonly GameWindow CompanionWindow;
    private readonly BardingList BardingListWindow;
    private readonly Configuration SavedSettings;
    private readonly TabBase PlatesTab;
    private readonly TabBase BardingSetsTab;

    #endregion

    #region Constructors

    public MainWindow(GameWindow companion_window, BardingList barding_list_window, Configuration saved_settings, TabBase plates_tab, TabBase barding_sets_tab) : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
    {
        this.CompanionWindow = companion_window;
        this.BardingListWindow = barding_list_window;
        this.SavedSettings = saved_settings;
        this.PlatesTab = plates_tab;
        this.BardingSetsTab = barding_sets_tab;
        this.IsOpen = true;
        this.ShowCloseButton = false;
        this.RespectCloseHotkey = false;
        this.DisableWindowSounds = true;
    }

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return this.CompanionWindow.IsOpen &&
               !this.BardingListWindow.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.CompanionWindow.TopRight);
    }

    // ImGui keeps the tab order a tab bar started with, so each order gets its own tab bar.
    public override void Draw()
    {
        var tabBarId = "setsFirst";
        var firstTab = this.BardingSetsTab;
        var secondTab = this.PlatesTab;
        if (this.SavedSettings.Plates.Count > 0)
        {
            tabBarId = "platesFirst";
            firstTab = this.PlatesTab;
            secondTab = this.BardingSetsTab;
        }

        if (ImGui.BeginTabBar(tabBarId))
        {
            firstTab.Draw();
            secondTab.Draw();
            ImGui.EndTabBar();
        }
    }

    #endregion
}
