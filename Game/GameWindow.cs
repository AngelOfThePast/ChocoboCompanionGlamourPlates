using System.Numerics;
using Dalamud.Game.NativeWrapper;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public class GameWindow(IGameGui game_gui, string addon_name)
{
    #region Properties

    public AtkUnitBasePtr Addon => game_gui.GetAddonByName(addon_name);

    public bool IsOpen => !this.Addon.IsNull &&
                          this.Addon.IsVisible;

    public Vector2 Position => this.Addon.Position;

    public Vector2 Size => new(this.Addon.ScaledWidth, this.Addon.ScaledHeight);

    public Vector2 TopRight => this.Position + new Vector2(this.Size.X, 0);

    #endregion
}
