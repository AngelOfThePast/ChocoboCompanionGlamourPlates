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
    private readonly WindowSystem WindowSystem = new("ChocoboCompanionGlamourPlates");
    private readonly BardingList BardingList;
    private readonly LargeText LargeText;
    private readonly SettingsWindow SettingsWindow;

    #endregion

    #region Constructors

    public Plugin(IDalamudPluginInterface plugin_interface, IGameGui game_gui, IDataManager data_manager, IAgentLifecycle agent_lifecycle, ITextureProvider texture_provider, ICommandManager command_manager)
    {
        this.PluginInterface = plugin_interface;
        this.CommandManager = command_manager;
        var configuration = Configuration.Load(plugin_interface);
        var bardingCatalog = new BardingCatalog(data_manager);
        var glamourSelection = new GlamourSelection(configuration, bardingCatalog);
        this.BardingList = new BardingList(game_gui, agent_lifecycle);
        this.SettingsWindow = new SettingsWindow(configuration, bardingCatalog);
        this.LargeText = new LargeText(plugin_interface);
        var pieceIcons = new PieceIcons(bardingCatalog, texture_provider);
        this.WindowSystem.AddWindow(new MainWindow(new GameWindow(game_gui, "Buddy"), this.BardingList, configuration, new PlatesTab(configuration, this.SettingsWindow, glamourSelection, bardingCatalog, pieceIcons, this.LargeText), new SetsTab(configuration, this.SettingsWindow, glamourSelection, bardingCatalog, pieceIcons, this.LargeText)));
        this.WindowSystem.AddWindow(this.SettingsWindow);
        this.WindowSystem.AddWindow(new ApplyButton(this.BardingList, glamourSelection, bardingCatalog));
        plugin_interface.UiBuilder.Draw += this.WindowSystem.Draw;
        plugin_interface.UiBuilder.OpenConfigUi += this.SettingsWindow.Toggle;
        command_manager.AddHandler(SettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = "Opens the settings for sorting and hiding." });
        command_manager.AddHandler(ShortSettingsCommand, new CommandInfo(this.OnSettingsCommand) { HelpMessage = $"Same as {SettingsCommand}." });
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.CommandManager.RemoveHandler(SettingsCommand);
        this.CommandManager.RemoveHandler(ShortSettingsCommand);
        this.PluginInterface.UiBuilder.Draw -= this.WindowSystem.Draw;
        this.PluginInterface.UiBuilder.OpenConfigUi -= this.SettingsWindow.Toggle;
        this.WindowSystem.RemoveAllWindows();
        this.LargeText.Dispose();
        this.BardingList.Dispose();
    }

    private void OnSettingsCommand(string command, string arguments)
    {
        this.SettingsWindow.Toggle();
    }

    #endregion
}
