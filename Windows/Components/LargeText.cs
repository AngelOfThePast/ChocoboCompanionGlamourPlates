using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Windows.Components;

public sealed class LargeText : IDisposable
{
    private const float FontSize = 24;

    private readonly IFontHandle font;

    public LargeText(IDalamudPluginInterface pluginInterface)
    {
        font = pluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(BuildFont);
    }

    public void Dispose()
    {
        font.Dispose();
    }

    public void Draw(string text)
    {
        using (font.Push())
        {
            ImGui.TextUnformatted(text);
        }
    }

    private static void BuildFont(IFontAtlasBuildToolkit toolkit)
    {
        toolkit.OnPreBuild(AddFont);
    }

    private static void AddFont(IFontAtlasBuildToolkitPreBuild toolkit)
    {
        toolkit.AddDalamudDefaultFont(FontSize);
    }
}
