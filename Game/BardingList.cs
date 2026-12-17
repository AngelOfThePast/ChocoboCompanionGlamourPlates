using System;
using Dalamud.Game.Agent;
using Dalamud.Game.Agent.AgentArgTypes;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ChocoboCompanionGlamourPlates;

public sealed unsafe class BardingList : GameWindow, IDisposable
{
    #region Fields

    private const string AddonName = "BuddyEquipList";
    private const int OpenListEvent = 16;
    private const int OpenListValueCount = 2;
    private const int PickBardingEvent = 20;
    private const int PickBardingValueCount = 3;

    private readonly IAgentLifecycle AgentLifecycle;

    #endregion

    #region Properties

    public BardingSlot? OpenSlot { get; private set; }

    #endregion

    #region Constructors

    public BardingList(IGameGui game_gui, IAgentLifecycle agent_lifecycle) : base(game_gui, AddonName)
    {
        this.AgentLifecycle = agent_lifecycle;
        agent_lifecycle.RegisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, this.OnCompanionWindowEvent);
    }

    #endregion

    #region Methods

    public void Dispose()
    {
        this.AgentLifecycle.UnregisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, this.OnCompanionWindowEvent);
    }

    public void PutOnPieceFrom(Outfit outfit, BardingSlot slot)
    {
        var wornPiece = Chocobo.ReadWornBarding().PieceFor(slot);
        var piece = outfit.PieceFor(slot);
        if (piece == wornPiece)
        {
            return;
        }

        if (piece == Chocobo.NoBarding)
        {
            // The game takes a piece off when the piece being worn is picked again.
            this.Pick(slot, wornPiece);
        }
        else
        {
            this.Pick(slot, piece);
        }
    }

    private void Pick(BardingSlot slot, byte barding)
    {
        if (!this.IsOpen)
        {
            return;
        }

        var values = stackalloc AtkValue[PickBardingValueCount];
        values[0].SetInt(PickBardingEvent);
        values[1].SetInt((int)slot);
        values[2].SetInt(barding);
        ((AtkUnitBase*)this.Addon.Address)->FireCallback(PickBardingValueCount, values, true);
    }

    private void OnCompanionWindowEvent(AgentEvent type, AgentArgs args)
    {
        if (args is not AgentReceiveEventArgs received ||
            received.ValueCount < OpenListValueCount)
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
            this.OpenSlot = slot;
        }
    }

    #endregion
}
