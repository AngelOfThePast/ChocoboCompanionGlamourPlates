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

    private readonly BardingList BardingList;
    private readonly GlamourSelection GlamourSelection;
    private readonly BardingCatalog BardingCatalog;

    #endregion

    #region Constructors

    public ApplyButton(BardingList barding_list, GlamourSelection glamour_selection, BardingCatalog barding_catalog) : base("##ApplyGlamourBarding", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing)
    {
        this.BardingList = barding_list;
        this.GlamourSelection = glamour_selection;
        this.BardingCatalog = barding_catalog;
        this.IsOpen = true;
        this.RespectCloseHotkey = false;
        this.DisableWindowSounds = true;
    }

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return this.BardingList.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.BardingList.Position + this.BardingList.Size * PositionInList);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);
    }

    public override void PostDraw()
    {
        ImGui.PopStyleVar(2);
    }

    public override void Draw()
    {
        var glamour = this.GlamourSelection.FindCurrent();
        if (glamour == null)
        {
            this.DrawDisabledButton("Choose a plate or set with Apply Glamour in the Companion window first");
            return;
        }

        if (this.BardingList.OpenSlot is not BardingSlot slot)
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

        var reasonNotWearable = this.BardingCatalog.FindReasonNotWearable(piece);
        if (reasonNotWearable != null)
        {
            this.DrawDisabledButton(reasonNotWearable);
            return;
        }

        if (Buttons.DrawText(Label, $"{glamour.Name}: {this.BardingCatalog.NameOf(piece)}", this.FindButtonSize()))
        {
            this.BardingList.PutOnPieceFrom(glamour, slot);
        }
    }

    private void DrawDisabledButton(string reason)
    {
        Buttons.DrawDisabledText(Label, reason, this.FindButtonSize());
    }

    private Vector2 FindButtonSize()
    {
        return Vector2.Max(this.BardingList.Size * SizeInList, ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2);
    }

    #endregion
}
