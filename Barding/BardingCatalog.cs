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

    private readonly ExcelSheet<BuddyEquip> Bardings;

    #endregion

    #region Properties

    public List<BardingSet> FullSets { get; } = [];

    #endregion

    #region Constructors

    public BardingCatalog(IDataManager data_manager)
    {
        this.Bardings = data_manager.GetExcelSheet<BuddyEquip>();
        foreach (var barding in this.Bardings.Where(b => b.RowId != Chocobo.NoBarding &&
                                                         b.RowId <= byte.MaxValue &&
                                                         !b.Name.IsEmpty)
                                             .OrderBy(b => b.Order))
        {
            var bardingId = (byte)barding.RowId;
            var bardingSet = new BardingSet(bardingId, barding.Name.ExtractText());
            if (barding.IconHead != 0)
            {
                bardingSet.Head = bardingId;
            }

            if (barding.IconBody != 0)
            {
                bardingSet.Body = bardingId;
            }

            if (barding.IconLegs != 0)
            {
                bardingSet.Legs = bardingId;
            }

            this.FullSets.Add(bardingSet);
        }
    }

    #endregion

    #region Methods

    public IEnumerable<BardingSet> GetOwnedSets(SetSortOrder sort_order)
    {
        var ownedSets = this.FullSets.Where(s => Chocobo.OwnsAllPieces(s));
        if (sort_order == SetSortOrder.Alphabetical)
        {
            return ownedSets.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return ownedSets;
    }

    public string NameOf(byte barding_id)
    {
        if (!this.Bardings.TryGetRow(barding_id, out var barding) ||
            barding.Name.IsEmpty)
        {
            return "None";
        }

        return barding.Name.ExtractText();
    }

    public uint IconOf(byte barding_id, BardingSlot slot)
    {
        if (this.Bardings.TryGetRow(barding_id, out var barding))
        {
            switch (slot)
            {
                case BardingSlot.Head:
                    return barding.IconHead;
                case BardingSlot.Body:
                    return barding.IconBody;
                case BardingSlot.Legs:
                    return barding.IconLegs;
                default:
                    throw new ArgumentOutOfRangeException(nameof(slot));
            }
        }

        return 0;
    }

    public bool TryFindReasonNotWearable(Outfit outfit, [NotNullWhen(true)] out string? reason)
    {
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            if (this.TryFindReasonNotWearable(outfit.PieceFor(slot), out reason))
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
        else if (this.Bardings.TryGetRow(barding_id, out var barding))
        {
            var grandCompany = barding.GrandCompany;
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
