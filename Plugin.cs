using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public sealed class Plugin : IDalamudPlugin
{
    #region Fields

    private const string SettingsCommand = "/cgpconfig";
    private const string ShortSettingsCommand = "/cgpcfg";

    private readonly IDalamudPluginInterface PluginInterface;
    private readonly ICommandManager CommandManager;
    private readonly WindowSystem Windows = new("ChocoboCompanionGlamourPlates");
    private readonly BardingList BardingListWindow;
    private readonly LargeText LargeFont;
    private readonly SettingsWindow SettingsScreen;

    #endregion

    #region Constructors

    public Plugin(IDalamudPluginInterface plugin_interface, IGameGui game_gui, IDataManager data_manager, IAgentLifecycle agent_lifecycle, ITextureProvider texture_provider, ICommandManager command_manager)
    {
        this.PluginInterface = plugin_interface;
        this.CommandManager = command_manager;
        var savedSettings = Configuration.Load(plugin_interface);
        var catalog = new BardingCatalog(data_manager);
        var selection = new GlamourSelection(savedSettings, catalog);
        this.BardingListWindow = new BardingList(game_gui, agent_lifecycle);
        this.SettingsScreen = new SettingsWindow(savedSettings, catalog);
        this.LargeFont = new LargeText(plugin_interface);
        var icons = new PieceIcons(catalog, texture_provider);
        this.Windows.AddWindow(new MainWindow(new GameWindow(game_gui, "Buddy"), this.BardingListWindow, savedSettings, new PlatesTab(savedSettings, this.SettingsScreen, selection, catalog, icons, this.LargeFont), new SetsTab(savedSettings, this.SettingsScreen, selection, catalog, icons, this.LargeFont)));
        this.Windows.AddWindow(this.SettingsScreen);
        this.Windows.AddWindow(new ApplyButton(this.BardingListWindow, selection, catalog));
        plugin_interface.UiBuilder.Draw += this.Windows.Draw;
        plugin_interface.UiBuilder.OpenConfigUi += this.SettingsScreen.Toggle;
        command_manager.AddHandler(SettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = "Opens the settings for sorting and hiding." });
        command_manager.AddHandler(ShortSettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = $"Same as {SettingsCommand}." });
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.CommandManager.RemoveHandler(SettingsCommand);
        this.CommandManager.RemoveHandler(ShortSettingsCommand);
        this.PluginInterface.UiBuilder.Draw -= this.Windows.Draw;
        this.PluginInterface.UiBuilder.OpenConfigUi -= this.SettingsScreen.Toggle;
        this.Windows.RemoveAllWindows();
        this.LargeFont.Dispose();
        this.BardingListWindow.Dispose();
    }

    private void OnSettingsCommand(string command, string arguments)
    {
        this.SettingsScreen.Toggle();
    }

    #endregion
}
