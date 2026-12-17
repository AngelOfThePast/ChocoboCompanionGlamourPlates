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

    private readonly BardingList BardingListWindow;
    private readonly GlamourSelection Selection;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Constructors

    public ApplyButton(BardingList barding_list_window, GlamourSelection selection, BardingCatalog catalog) : base("##ApplyGlamourBarding", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing)
    {
        this.BardingListWindow = barding_list_window;
        this.Selection = selection;
        this.Catalog = catalog;
        this.IsOpen = true;
        this.RespectCloseHotkey = false;
        this.DisableWindowSounds = true;
    }

    #endregion

    #region Methods

    public override bool DrawConditions()
    {
        return this.BardingListWindow.IsOpen;
    }

    public override void PreDraw()
    {
        ImGui.SetNextWindowPos(this.BardingListWindow.Position + this.BardingListWindow.Size * PositionInList);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);
    }

    public override void PostDraw()
    {
        ImGui.PopStyleVar(2);
    }

    public override void Draw()
    {
        if (!this.Selection.TryFindCurrent(out var glamour))
        {
            this.DrawDisabledButton("Choose a plate or set with Apply Glamour in the Companion window first");
            return;
        }

        if (!this.BardingListWindow.TryGetOpenSlot(out var slot))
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

        if (this.Catalog.TryFindReasonNotWearable(piece, out var reasonNotWearable))
        {
            this.DrawDisabledButton(reasonNotWearable);
            return;
        }

        if (Buttons.DrawText(Label, $"{glamour.Name}: {this.Catalog.NameOf(piece)}", this.FindButtonSize()))
        {
            this.BardingListWindow.PutOnPieceFrom(glamour, slot);
        }
    }

    private void DrawDisabledButton(string reason)
    {
        Buttons.DrawDisabledText(Label, reason, this.FindButtonSize());
    }

    private Vector2 FindButtonSize()
    {
        return Vector2.Max(this.BardingListWindow.Size * SizeInList, ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2);
    }

    #endregion
}
