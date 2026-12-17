using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates;

public sealed class MainWindow : Window
{
    #region Fields

    private readonly GameWindow companionWindow;
    private readonly BardingList bardingList;
    private readonly Configuration configuration;
    private readonly GlamourTab platesTab;
    private readonly GlamourTab setsTab;

    #endregion

    #region Constructors

    public MainWindow(GameWindow companion_window, BardingList barding_list, Configuration configuration, GlamourTab plates_tab, GlamourTab sets_tab) : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
    {
        this.companionWindow = companion_window;
        this.bardingList = barding_list;
        this.configuration = configuration;
        this.platesTab = plates_tab;
        this.setsTab = sets_tab;
        this.IsOpen = true;
        this.ShowCloseButton = false;
        this.RespectCloseHotkey = false;
        this.DisableWindowSounds = true;
    }

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return this.companionWindow.IsOpen &&
               !this.bardingList.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.companionWindow.TopRight);
    }

    // ImGui keeps the tab order a tab bar started with, so each order gets its own tab bar.
    public override void Draw()
    {
        if (this.configuration.Plates.Count > 0)
        {
            DrawTabs("platesFirst", this.platesTab, this.setsTab);
        }
        else
        {
            DrawTabs("setsFirst", this.setsTab, this.platesTab);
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
