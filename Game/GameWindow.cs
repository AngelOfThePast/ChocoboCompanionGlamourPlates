using System.Numerics;
using Dalamud.Game.NativeWrapper;
using Dalamud.Plugin.Services;

namespace ChocoboCompanionGlamourPlates.Game;

public sealed class GameWindow(IGameGui gameGui, string addonName)
{
    public AtkUnitBasePtr Addon => gameGui.GetAddonByName(addonName);

    public bool IsOpen => !Addon.IsNull && Addon.IsVisible;

    public Vector2 Position => Addon.Position;

    public Vector2 Size => new(Addon.ScaledWidth, Addon.ScaledHeight);

    public Vector2 TopRight => Position + new Vector2(Size.X, 0);
}
