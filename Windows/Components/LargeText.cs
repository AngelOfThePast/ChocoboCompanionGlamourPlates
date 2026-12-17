using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class LargeText(IDalamudPluginInterface pluginInterface) : IDisposable
{
    private const float FontSize = 24;

    private readonly IFontHandle font = pluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(
        handle => handle.OnPreBuild(toolkit => toolkit.AddDalamudDefaultFont(FontSize)));

    public void Dispose() => font.Dispose();

    public void Draw(string text)
    {
        using var pushedFont = font.Push();
        ImGui.TextUnformatted(text);
    }
}
