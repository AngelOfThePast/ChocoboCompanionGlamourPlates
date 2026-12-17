using System.Numerics;
using Dalamud.Game.NativeWrapper;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates;

public class GameWindow(IGameGui gameGui, string addonName)
{
    #region Properties

    public AtkUnitBasePtr Addon => gameGui.GetAddonByName(addonName);

    public bool IsOpen => !Addon.IsNull &&
                          Addon.IsVisible;

    public Vector2 Position => Addon.Position;

    public Vector2 Size => new(Addon.ScaledWidth, Addon.ScaledHeight);

    public Vector2 TopRight => Position + new Vector2(Size.X, 0);

    #endregion
}
