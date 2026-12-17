using System;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ChocoboCompanionGlamourPlates.Game;

public sealed unsafe class BardingList : IDisposable
{
    private const string AppearanceAddonName = "BuddyAppearance";
    private const string ListAddonName = "BuddyEquipList";
    private const int OpenListEvent = 16;
    private const int PickBardingEvent = 20;

    private readonly Hook<AtkUnitBase.Delegates.FireCallback> callbackHook;

    public BardingList(IGameGui gameGui, IGameInteropProvider interop)
    {
        Window = new GameWindow(gameGui, ListAddonName);
        callbackHook = interop.HookFromAddress<AtkUnitBase.Delegates.FireCallback>(
            (nint)AtkUnitBase.MemberFunctionPointers.FireCallback, OnCallback);
        callbackHook.Enable();
    }

    public GameWindow Window { get; }

    public BardingSlot? OpenSlot { get; private set; }

    public void Dispose() => callbackHook.Dispose();

    public void PutOnPieceFrom(BardingSet set, BardingSlot slot)
    {
        var wornPiece = Chocobo.ReadWornBarding().PieceFor(slot);
        var piece = set.PieceFor(slot);
        if (piece == wornPiece)
            return;

        // The game takes a piece off when the piece being worn is picked again.
        var pieceToPick = piece == Chocobo.NoBarding ? wornPiece : piece;
        Pick(slot, pieceToPick);
    }

    private void Pick(BardingSlot slot, byte barding)
    {
        if (!Window.IsOpen)
            return;

        var values = stackalloc AtkValue[3];
        values[0].SetInt(PickBardingEvent);
        values[1].SetInt((int)slot);
        values[2].SetInt(barding);
        ((AtkUnitBase*)Window.Addon.Address)->FireCallback(3, values, true);
    }

    private bool OnCallback(AtkUnitBase* addon, uint valueCount, AtkValue* values, bool close)
    {
        if (valueCount >= 2 && values[0].Int == OpenListEvent && addon->NameString == AppearanceAddonName)
            OpenSlot = (BardingSlot)values[1].Int;

        return callbackHook.Original(addon, valueCount, values, close);
    }
}
