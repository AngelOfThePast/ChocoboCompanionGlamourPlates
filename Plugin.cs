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
    private readonly LargeText largeText;
    private readonly SettingsWindow settingsWindow;

    public Plugin(IDalamudPluginInterface pluginInterface, IGameGui gameGui, IDataManager dataManager, IAgentLifecycle agentLifecycle, ITextureProvider textureProvider, ICommandManager commandManager)
    {
        this.pluginInterface = pluginInterface;
        this.commandManager = commandManager;
        var configuration = Configuration.Load(pluginInterface);
        var companionWindow = new GameWindow(gameGui, "Buddy");
        var bardingCatalog = new BardingCatalog(dataManager);
        var glamourSelection = new GlamourSelection(configuration, bardingCatalog);
        bardingList = new BardingList(gameGui, agentLifecycle);
        settingsWindow = new SettingsWindow(configuration, bardingCatalog);
        largeText = new LargeText(pluginInterface);
        var pieceIcons = new PieceIcons(bardingCatalog, textureProvider);
        var platesTab = new PlatesTab(configuration, settingsWindow, glamourSelection, bardingCatalog, pieceIcons, largeText);
        var setsTab = new SetsTab(configuration, settingsWindow, glamourSelection, bardingCatalog, pieceIcons, largeText);
        windowSystem.AddWindow(new MainWindow(companionWindow, bardingList, configuration, platesTab, setsTab));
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
        largeText.Dispose();
        bardingList.Dispose();
    }

    private void OnSettingsCommand(string command, string arguments)
    {
        settingsWindow.Toggle();
    }
}
