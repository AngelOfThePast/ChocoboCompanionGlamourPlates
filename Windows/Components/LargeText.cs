using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

public sealed class LargeText : IDisposable
{
    #region Fields

    private const float FontSize = 24;

    private readonly IFontHandle font;

    #endregion

    #region Constructors

    public LargeText(IDalamudPluginInterface plugin_interface)
    {
        this.font = plugin_interface.UiBuilder.FontAtlas.NewDelegateFontHandle(BuildFont);
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.font.Dispose();
    }

    public void Draw(string text)
    {
        using (this.font.Push())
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

    #endregion
}
