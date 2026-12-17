using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using ChocoboCompanionGlamourPlates.Windows;
using ChocoboCompanionGlamourPlates.Windows.Components;
using ChocoboCompanionGlamourPlates.Windows.Settings;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public sealed class Plugin : IDalamudPlugin
{
    private const string SettingsCommand = "/cgpconfig";
    private const string ShortSettingsCommand = "/cgpcfg";

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly ICommandManager commandManager;
    private readonly WindowSystem windowSystem = new("ChocoboCompanionGlamourPlates");
    private readonly BardingList bardingList;
    private readonly MainWindow mainWindow;
    private readonly SettingsWindow settingsWindow;

    public Plugin(IDalamudPluginInterface pluginInterface, IGameGui gameGui, IDataManager dataManager, IGameInteropProvider interop, ITextureProvider textureProvider, ICommandManager commandManager)
    {
        this.pluginInterface = pluginInterface;
        this.commandManager = commandManager;
        var configuration = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        configuration.CloseNumberGaps();
        var companionWindow = new GameWindow(gameGui, "Buddy");
        var bardingCatalog = new BardingCatalog(dataManager);
        var glamourSelection = new GlamourSelection(configuration, bardingCatalog, pluginInterface);
        bardingList = new BardingList(gameGui, interop);
        settingsWindow = new SettingsWindow(configuration, bardingCatalog, pluginInterface);
        mainWindow = new MainWindow(companionWindow, bardingList, configuration, settingsWindow, glamourSelection, bardingCatalog, new PieceIcons(bardingCatalog, textureProvider), pluginInterface);
        windowSystem.AddWindow(mainWindow);
        windowSystem.AddWindow(settingsWindow);
        windowSystem.AddWindow(new ApplyButton(bardingList, glamourSelection, bardingCatalog));
        pluginInterface.UiBuilder.Draw += windowSystem.Draw;
        pluginInterface.UiBuilder.OpenConfigUi += settingsWindow.Toggle;
        commandManager.AddHandler(SettingsCommand, new CommandInfo(OnSettingsCommand) { HelpMessage = "Opens the settings for sorting and hiding." });
        commandManager.AddHandler(ShortSettingsCommand, new CommandInfo(OnSettingsCommand) { HelpMessage = $"Same as {SettingsCommand}." });
    }

    public void Dispose()
    {
        commandManager.RemoveHandler(SettingsCommand);
        commandManager.RemoveHandler(ShortSettingsCommand);
        pluginInterface.UiBuilder.Draw -= windowSystem.Draw;
        pluginInterface.UiBuilder.OpenConfigUi -= settingsWindow.Toggle;
        windowSystem.RemoveAllWindows();
        mainWindow.Dispose();
        bardingList.Dispose();
    }

    private void OnSettingsCommand(string command, string arguments) => settingsWindow.Toggle();
}
