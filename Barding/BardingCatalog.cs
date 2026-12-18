using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingCatalog
{
    #region Fields

    private readonly ExcelSheet<BuddyEquip> BuddyEquipSheet;

    #endregion

    #region Properties

    public List<BardingSet> AllBardingSets { get; } = [];

    #endregion

    #region Constructors

    public BardingCatalog(IDataManager data_manager)
    {
        this.BuddyEquipSheet = data_manager.GetExcelSheet<BuddyEquip>();
        foreach (var buddyEquip in this.BuddyEquipSheet.Where(b => b.RowId != Chocobo.NoBarding &&
                                                                   b.RowId <= byte.MaxValue &&
                                                                   !b.Name.IsEmpty)
                                                       .OrderBy(b => b.Order))
        {
            var bardingSetId = (byte)buddyEquip.RowId;
            var bardingSet = new BardingSet(bardingSetId, buddyEquip.Name.ExtractText());
            foreach (var slot in Enum.GetValues<BardingSlot>().Where(s => this.IconOf(bardingSetId, s) != 0))
            {
                // The game numbers each barding with the number of the barding set it belongs to.
                bardingSet.Bardings[(int)slot] = bardingSetId;
            }

            this.AllBardingSets.Add(bardingSet);
        }
    }

    #endregion

    #region Methods

    public IEnumerable<BardingSet> GetOwnedBardingSets(BardingSetSortOrder sort_order)
    {
        var ownedBardingSets = this.AllBardingSets.Where(s => Chocobo.OwnsAllBardings(s));
        if (sort_order == BardingSetSortOrder.Alphabetical)
        {
            return ownedBardingSets.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return ownedBardingSets;
    }

    public string NameOf(byte barding_id)
    {
        if (!this.BuddyEquipSheet.TryGetRow(barding_id, out var buddyEquip) ||
            buddyEquip.Name.IsEmpty)
        {
            return "None";
        }

        return buddyEquip.Name.ExtractText();
    }

    public uint IconOf(byte barding_id, BardingSlot slot)
    {
        if (!this.BuddyEquipSheet.TryGetRow(barding_id, out var buddyEquip))
        {
            return 0;
        }

        switch (slot)
        {
            case BardingSlot.Head:
                return buddyEquip.IconHead;
            case BardingSlot.Body:
                return buddyEquip.IconBody;
            case BardingSlot.Legs:
                return buddyEquip.IconLegs;
            default:
                throw new ArgumentOutOfRangeException(nameof(slot));
        }
    }

    public bool TryFindReasonNotWearable(Outfit outfit, [NotNullWhen(true)] out string? reason)
    {
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            if (this.TryFindReasonNotWearable(outfit.BardingFor(slot), out reason))
            {
                return true;
            }
        }

        reason = null;
        return false;
    }

    public bool TryFindReasonNotWearable(byte barding_id, [NotNullWhen(true)] out string? reason)
    {
        reason = null;
        if (!Chocobo.Owns(barding_id))
        {
            reason = $"This character doesn't own {this.NameOf(barding_id)}";
        }
        else if (this.BuddyEquipSheet.TryGetRow(barding_id, out var buddyEquip))
        {
            var grandCompany = buddyEquip.GrandCompany;
            if (grandCompany.RowId != 0 &&
                !Chocobo.IsInGrandCompany(grandCompany.RowId))
            {
                reason = $"{this.NameOf(barding_id)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
            }
        }

        return reason != null;
    }

    #endregion
}
