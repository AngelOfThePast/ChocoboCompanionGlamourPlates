using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates;

public sealed class MainWindow : Window
{
    #region Fields

    private readonly GameWindow CompanionWindow;
    private readonly BardingList BardingList;
    private readonly Configuration Configuration;
    private readonly GlamourTab PlatesTab;
    private readonly GlamourTab SetsTab;

    #endregion

    #region Constructors

    public MainWindow(GameWindow companion_window, BardingList barding_list, Configuration configuration, GlamourTab plates_tab, GlamourTab sets_tab) : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
    {
        this.CompanionWindow = companion_window;
        this.BardingList = barding_list;
        this.Configuration = configuration;
        this.PlatesTab = plates_tab;
        this.SetsTab = sets_tab;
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
               !this.BardingList.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.CompanionWindow.TopRight);
    }

    // ImGui keeps the tab order a tab bar started with, so each order gets its own tab bar.
    public override void Draw()
    {
        if (this.Configuration.Plates.Count > 0)
        {
            DrawTabs("platesFirst", this.PlatesTab, this.SetsTab);
        }
        else
        {
            DrawTabs("setsFirst", this.SetsTab, this.PlatesTab);
        }
    }

    private static void DrawTabs(string id, GlamourTab first_tab, GlamourTab second_tab)
    {
        if (ImGui.BeginTabBar(id))
        {
            first_tab.Draw();
            second_tab.Draw();
            ImGui.EndTabBar();
        }
    }

    #endregion
}
