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

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly ICommandManager commandManager;
    private readonly WindowSystem windowSystem = new("ChocoboCompanionGlamourPlates");
    private readonly BardingList bardingList;
    private readonly LargeText largeText;
    private readonly SettingsWindow settingsWindow;

    #endregion

    #region Constructors

    public Plugin(IDalamudPluginInterface plugin_interface, IGameGui game_gui, IDataManager data_manager, IAgentLifecycle agent_lifecycle, ITextureProvider texture_provider, ICommandManager command_manager)
    {
        this.pluginInterface = plugin_interface;
        this.commandManager = command_manager;
        var configuration = Configuration.Load(plugin_interface);
        var bardingCatalog = new BardingCatalog(data_manager);
        var glamourSelection = new GlamourSelection(configuration, bardingCatalog);
        this.bardingList = new BardingList(game_gui, agent_lifecycle);
        this.settingsWindow = new SettingsWindow(configuration, bardingCatalog);
        this.largeText = new LargeText(plugin_interface);
        var pieceIcons = new PieceIcons(bardingCatalog, texture_provider);
        this.windowSystem.AddWindow(new MainWindow(new GameWindow(game_gui, "Buddy"), this.bardingList, configuration, new PlatesTab(configuration, this.settingsWindow, glamourSelection, bardingCatalog, pieceIcons, this.largeText), new SetsTab(configuration, this.settingsWindow, glamourSelection, bardingCatalog, pieceIcons, this.largeText)));
        this.windowSystem.AddWindow(this.settingsWindow);
        this.windowSystem.AddWindow(new ApplyButton(this.bardingList, glamourSelection, bardingCatalog));
        plugin_interface.UiBuilder.Draw += this.windowSystem.Draw;
        plugin_interface.UiBuilder.OpenConfigUi += this.settingsWindow.Toggle;
        command_manager.AddHandler(SettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = "Opens the settings for sorting and hiding." });
        command_manager.AddHandler(ShortSettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = $"Same as {SettingsCommand}." });
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.commandManager.RemoveHandler(SettingsCommand);
        this.commandManager.RemoveHandler(ShortSettingsCommand);
        this.pluginInterface.UiBuilder.Draw -= this.windowSystem.Draw;
        this.pluginInterface.UiBuilder.OpenConfigUi -= this.settingsWindow.Toggle;
        this.windowSystem.RemoveAllWindows();
        this.largeText.Dispose();
        this.bardingList.Dispose();
    }

    private void OnSettingsCommand(string command, string arguments)
    {
        this.settingsWindow.Toggle();
    }

    #endregion
}
