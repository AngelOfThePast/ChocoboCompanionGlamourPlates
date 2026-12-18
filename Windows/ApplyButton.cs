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
    private readonly OutfitSelection Selection;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Constructors

    public ApplyButton(BardingList barding_list_window, OutfitSelection selection, BardingCatalog catalog) : base("##ApplyGlamourBarding", ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing)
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
        var buttonSize = Vector2.Max(this.BardingListWindow.Size * SizeInList, ImGui.CalcTextSize(Label) + ImGui.GetStyle().FramePadding * 2);
        if (!this.Selection.TryFindCurrent(out var outfit))
        {
            Buttons.DrawDisabledText(Label, "Choose a plate or barding set with Apply Glamour in the Companion window first", buttonSize);
        }
        else if (!this.BardingListWindow.TryGetOpenSlot(out var slot))
        {
            Buttons.DrawDisabledText(Label, "Close this list and open it again", buttonSize);
        }
        else
        {
            var barding = outfit.BardingFor(slot);
            if (barding == Chocobo.ReadWornBarding().BardingFor(slot))
            {
                Buttons.DrawDisabledText(Label, $"Already wearing the barding from {outfit.Name}", buttonSize);
            }
            else if (this.Catalog.TryFindReasonNotWearable(barding, out var reasonNotWearable))
            {
                Buttons.DrawDisabledText(Label, reasonNotWearable, buttonSize);
            }
            else if (Buttons.DrawText(Label, $"{outfit.Name}: {this.Catalog.NameOf(barding)}", buttonSize))
            {
                this.BardingListWindow.PutOnBardingFrom(outfit, slot);
            }
        }
    }

    #endregion
}
