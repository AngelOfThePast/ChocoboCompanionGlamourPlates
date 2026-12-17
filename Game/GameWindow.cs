using System.Numerics;
using Dalamud.Game.NativeWrapper;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public class GameWindow
{
    #region Fields

    private readonly IGameGui GameGui;
    private readonly string AddonName;

    #endregion

    #region Properties

    public AtkUnitBasePtr Addon => this.GameGui.GetAddonByName(this.AddonName);

    public bool IsOpen => !this.Addon.IsNull &&
                          this.Addon.IsVisible;

    public Vector2 Position => this.Addon.Position;

    public Vector2 Size => new(this.Addon.ScaledWidth, this.Addon.ScaledHeight);

    public Vector2 TopRight => this.Position + new Vector2(this.Size.X, 0);

    #endregion

    #region Constructors

    public GameWindow(IGameGui game_gui, string addon_name)
    {
        this.GameGui = game_gui;
        this.AddonName = addon_name;
    }

    #endregion
}
