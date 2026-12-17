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

    public MainWindow(GameWindow companionWindow, BardingList bardingList, Configuration configuration, GlamourTab platesTab, GlamourTab setsTab) : base("Companion Glamour Plates", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoCollapse)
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

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return companionWindow.IsOpen &&
               !bardingList.IsOpen;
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
            DrawTabs("platesFirst", platesTab, setsTab);
        }
        else
        {
            DrawTabs("setsFirst", setsTab, platesTab);
        }
    }

    private static void DrawTabs(string id, GlamourTab firstTab, GlamourTab secondTab)
    {
        if (ImGui.BeginTabBar(id))
        {
            firstTab.Draw();
            secondTab.Draw();
            ImGui.EndTabBar();
        }
    }

    #endregion
}
