using System.Numerics;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Windows.Components;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class ApplyButton : Window
{
    public const string Label = "Apply Glamour Barding";
    private static readonly Vector2 PositionInList = new(0.0875f, 0.917f);
    private static readonly Vector2 SizeInList = new(0.365f, 0.045f);

    private readonly BardingList bardingList;
    private readonly GlamourSelection glamourSelection;
    private readonly BardingCatalog bardingCatalog;

    public ApplyButton(BardingList bardingList, GlamourSelection glamourSelection, BardingCatalog bardingCatalog)
        : base("##ApplyGlamourBarding", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing)
    {
        this.bardingList = bardingList;
        this.glamourSelection = glamourSelection;
        this.bardingCatalog = bardingCatalog;
        IsOpen = true;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
    }

    public override bool DrawConditions()
    {
        return bardingList.Window.IsOpen;
    }

    public override void PreDraw()
    {
        var list = bardingList.Window;
        ImGui.SetNextWindowPos(list.Position + list.Size * PositionInList);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);
    }

    public override void PostDraw()
    {
        ImGui.PopStyleVar(2);
    }

    public override void Draw()
    {
        var set = glamourSelection.FindCurrent();
        if (set == null)
        {
            DrawDisabledButton("Choose a plate or set with Apply Glamour in the Companion window first");
            return;
        }

        if (bardingList.OpenSlot == null)
        {
            DrawDisabledButton("Close this list and open it again");
            return;
        }

        var slot = bardingList.OpenSlot.Value;
        var piece = set.PieceFor(slot);
        if (piece == Chocobo.ReadWornBarding().PieceFor(slot))
        {
            DrawDisabledButton($"Already wearing the piece from {set.Name}");
            return;
        }

        var reasonNotWearable = bardingCatalog.FindReasonNotWearable(piece);
        if (reasonNotWearable != null)
        {
            DrawDisabledButton(reasonNotWearable);
            return;
        }

        if (Buttons.DrawText(Label, $"{set.Name}: {bardingCatalog.NameOf(piece)}", FindButtonSize()))
        {
            bardingList.PutOnPieceFrom(set, slot);
        }
    }

    private void DrawDisabledButton(string reason)
    {
        Buttons.DrawDisabledText(Label, reason, FindButtonSize());
    }

    private Vector2 FindButtonSize()
    {
        var size = bardingList.Window.Size * SizeInList;
        var smallestSize = ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2;
        return Vector2.Max(size, smallestSize);
    }
}
