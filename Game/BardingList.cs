using System;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Game.Agent;
using Dalamud.Game.Agent.AgentArgTypes;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ChocoboCompanionGlamourPlates.Game;

public sealed unsafe class BardingList : IDisposable
{
    private const string AddonName = "BuddyEquipList";
    private const int OpenListEvent = 16;
    private const int OpenListValueCount = 2;
    private const int PickBardingEvent = 20;
    private const int PickBardingValueCount = 3;

    private readonly IAgentLifecycle agentLifecycle;

    public BardingList(IGameGui gameGui, IAgentLifecycle agentLifecycle)
    {
        this.agentLifecycle = agentLifecycle;
        Window = new GameWindow(gameGui, AddonName);
        agentLifecycle.RegisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, OnCompanionWindowEvent);
    }

    public GameWindow Window { get; }

    public BardingSlot? OpenSlot { get; private set; }

    public void Dispose()
    {
        agentLifecycle.UnregisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, OnCompanionWindowEvent);
    }

    public void PutOnPieceFrom(BardingSet set, BardingSlot slot)
    {
        var wornPiece = Chocobo.ReadWornBarding().PieceFor(slot);
        var piece = set.PieceFor(slot);
        if (piece == wornPiece)
        {
            return;
        }

        if (piece == Chocobo.NoBarding)
        {
            // The game takes a piece off when the piece being worn is picked again.
            Pick(slot, wornPiece);
        }
        else
        {
            Pick(slot, piece);
        }
    }

    private void Pick(BardingSlot slot, byte barding)
    {
        if (!Window.IsOpen)
        {
            return;
        }

        var values = stackalloc AtkValue[PickBardingValueCount];
        values[0].SetInt(PickBardingEvent);
        values[1].SetInt((int)slot);
        values[2].SetInt(barding);

        var addon = (AtkUnitBase*)Window.Addon.Address;
        addon->FireCallback(PickBardingValueCount, values, true);
    }

    private void OnCompanionWindowEvent(AgentEvent type, AgentArgs args)
    {
        var received = args as AgentReceiveEventArgs;
        if (received == null || received.ValueCount < OpenListValueCount)
        {
            return;
        }

        var values = (AtkValue*)received.AtkValues;
        if (values[0].Int != OpenListEvent)
        {
            return;
        }

        var slot = (BardingSlot)values[1].Int;
        if (Enum.IsDefined(slot))
        {
            OpenSlot = slot;
        }
    }
}
