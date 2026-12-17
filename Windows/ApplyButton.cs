using System.Numerics;
using ChocoboCompanionGlamourPlates.Barding;
using ChocoboCompanionGlamourPlates.Game;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace ChocoboCompanionGlamourPlates.Windows;

public sealed class ApplyButton : Window
{
    private const string Label = "Apply Glamour Barding";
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

    public override bool DrawConditions() => bardingList.Window.IsOpen;

    public override void PreDraw()
    {
        var list = bardingList.Window;
        ImGui.SetNextWindowPos(list.Position + list.Size * PositionInList);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);
    }

    public override void PostDraw() => ImGui.PopStyleVar(2);

    public override void Draw()
    {
        var selectedSet = glamourSelection.Current;
        var reasonNotToApply = FindReasonNotToApply(selectedSet);

        ImGui.BeginDisabled(reasonNotToApply != null);
        if (ImGui.Button(Label, FitLabel(bardingList.Window.Size * SizeInList)))
            bardingList.PutOnPieceFrom(selectedSet!, bardingList.OpenSlot!.Value);
        ImGui.EndDisabled();

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(reasonNotToApply ?? DescribePiece(selectedSet!));
    }

    private static Vector2 FitLabel(Vector2 size)
    {
        var smallestSize = ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2;
        return Vector2.Max(size, smallestSize);
    }

    private string DescribePiece(BardingSet set) =>
        $"{set.Name}: {bardingCatalog.NameOf(set.PieceFor(bardingList.OpenSlot!.Value))}";

    private string? FindReasonNotToApply(BardingSet? selectedSet)
    {
        if (selectedSet == null)
            return "Choose a plate or set with Apply Glamour in the Companion window first";
        if (bardingList.OpenSlot is not { } slot)
            return "Close this list and open it again";

        var piece = selectedSet.PieceFor(slot);
        if (piece == Chocobo.ReadWornBarding().PieceFor(slot))
            return $"Already wearing the piece from {selectedSet.Name}";
        return bardingCatalog.FindReasonNotWearable(piece);
    }
}
