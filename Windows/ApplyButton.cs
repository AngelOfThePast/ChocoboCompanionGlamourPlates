using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates;

public sealed class ApplyButton : Window
{
    #region Fields

    public const string Label = "Apply Glamour Barding";
    private static readonly Vector2 PositionInList = new(0.0875f, 0.917f);
    private static readonly Vector2 SizeInList = new(0.365f, 0.045f);

    private readonly BardingList bardingList;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;

    #endregion

    #region Constructors

    public ApplyButton(BardingList barding_list, GlamourSelection glamour_selection, BardingCatalog barding_catalog) : base("##ApplyGlamourBarding", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing)
    {
        this.bardingList = barding_list;
        this.glamourSelection = glamour_selection;
        this.bardingCatalog = barding_catalog;
        this.IsOpen = true;
        this.RespectCloseHotkey = false;
        this.DisableWindowSounds = true;
    }

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return this.bardingList.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.bardingList.Position + this.bardingList.Size * PositionInList);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);
    }

    public override void PostDraw()
    {
        ImGui.PopStyleVar(2);
    }

    public override void Draw()
    {
        var glamour = this.glamourSelection.FindCurrent();
        if (glamour == null)
        {
            this.DrawDisabledButton("Choose a plate or set with Apply Glamour in the Companion window first");
            return;
        }

        if (this.bardingList.OpenSlot is not BardingSlot slot)
        {
            this.DrawDisabledButton("Close this list and open it again");
            return;
        }

        var piece = glamour.PieceFor(slot);
        if (piece == Chocobo.ReadWornBarding().PieceFor(slot))
        {
            this.DrawDisabledButton($"Already wearing the piece from {glamour.Name}");
            return;
        }

        var reasonNotWearable = this.bardingCatalog.FindReasonNotWearable(piece);
        if (reasonNotWearable != null)
        {
            this.DrawDisabledButton(reasonNotWearable);
            return;
        }

        if (Buttons.DrawText(Label, $"{glamour.Name}: {this.bardingCatalog.NameOf(piece)}", this.FindButtonSize()))
        {
            this.bardingList.PutOnPieceFrom(glamour, slot);
        }
    }

    private void DrawDisabledButton(string reason)
    {
        Buttons.DrawDisabledText(Label, reason, this.FindButtonSize());
    }

    private Vector2 FindButtonSize()
    {
        return Vector2.Max(this.bardingList.Size * SizeInList, ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2);
    }

    #endregion
}
