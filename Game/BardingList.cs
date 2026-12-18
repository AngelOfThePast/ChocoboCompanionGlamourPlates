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

    private BardingSlot? OpenSlot { get; set; }

    #endregion

    #region Constructors

    public BardingList(IGameGui game_gui, IAgentLifecycle agent_lifecycle) : base(game_gui, AddonName)
    {
        this.AgentLifecycle = agent_lifecycle;
        agent_lifecycle.RegisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, this.OnCompanionWindowEvent);
    }

    #endregion

    #region Methods

    public void Dispose() => this.AgentLifecycle.UnregisterListener(AgentEvent.PreReceiveEvent, AgentId.Buddy, this.OnCompanionWindowEvent);

    public void PutOnBardingFrom(Outfit outfit, BardingSlot slot)
    {
        if (this.IsOpen)
        {
            var wornBarding = Chocobo.ReadWornBarding().BardingFor(slot);
            var barding = outfit.BardingFor(slot);
            if (barding != wornBarding)
            {
                var bardingToPick = barding;
                if (barding == Chocobo.NoBarding)
                {
                    // The game takes a barding off when the barding being worn is picked again.
                    bardingToPick = wornBarding;
                }

                var values = stackalloc AtkValue[PickBardingValueCount];
                values[0].SetInt(PickBardingEvent);
                values[1].SetInt((int)slot);
                values[2].SetInt(bardingToPick);
                ((AtkUnitBase*)this.Addon.Address)->FireCallback(PickBardingValueCount, values, true);
            }
        }
    }

    public bool TryGetOpenSlot(out BardingSlot slot)
    {
        slot = this.OpenSlot.GetValueOrDefault();
        return this.OpenSlot.HasValue;
    }

    private void OnCompanionWindowEvent(AgentEvent type, AgentArgs args)
    {
        // Only receive events are listened to, so the arguments always hold received values.
        var received = (AgentReceiveEventArgs)args;
        if (received.ValueCount >= OpenListValueCount)
        {
            var values = (AtkValue*)received.AtkValues;
            if (values[0].Int == OpenListEvent)
            {
                var slot = (BardingSlot)values[1].Int;
                if (Enum.IsDefined(slot))
                {
                    this.OpenSlot = slot;
                }
            }
        }
    }

    #endregion
}
