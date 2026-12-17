using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

public sealed class LargeText : IDisposable
{
    #region Fields

    private const float FontSize = 24;

    private readonly IFontHandle Font;

    #endregion

    #region Constructors

    public LargeText(IDalamudPluginInterface plugin_interface)
    {
        this.Font = plugin_interface.UiBuilder.FontAtlas.NewDelegateFontHandle(t => t.OnPreBuild(p => p.AddDalamudDefaultFont(FontSize)));
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.Font.Dispose();
    }

    public void Draw(string text)
    {
        using (this.Font.Push())
        {
            ImGui.TextUnformatted(text);
        }
    }

    #endregion
}
