using System;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace ChocoboCompanionGlamourPlates;

public sealed class SearchBox
{
    #region Fields

    private const int MaxLength = 40;
    public const float UnscaledWidth = 200;
    public const float FullWidth = -1;

    private readonly string Hint;
    private string Text = string.Empty;

    #endregion

    #region Constructors

    public SearchBox(string hint)
    {
        this.Hint = hint;
    }

    #endregion

    #region Methods

    public void Draw(float box_width)
    {
        ImGui.SetNextItemWidth(box_width);
        ImGui.InputTextWithHint("##search", this.Hint, ref this.Text, MaxLength);
    }

    public void Clear()
    {
        this.Text = string.Empty;
    }

    public bool Matches(Outfit outfit)
    {
        return outfit.Name.Contains(this.Text.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    #endregion
}
