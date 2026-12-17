using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingCatalog
{
    #region Fields

    private readonly ExcelSheet<BuddyEquip> bardings;

    #endregion

    #region Properties

    public List<BardingSet> FullSets { get; } = [];

    #endregion

    #region Constructors

    public BardingCatalog(IDataManager data_manager)
    {
        this.bardings = data_manager.GetExcelSheet<BuddyEquip>();
        foreach (var barding in this.bardings.Where(b => b.RowId != Chocobo.NoBarding &&
                                                         b.RowId <= byte.MaxValue &&
                                                         !b.Name.IsEmpty)
                                             .OrderBy(b => b.Order))
        {
            var id = (byte)barding.RowId;
            var set = new BardingSet(id, barding.Name.ExtractText());
            if (barding.IconHead != 0)
            {
                set.Head = id;
            }

            if (barding.IconBody != 0)
            {
                set.Body = id;
            }

            if (barding.IconLegs != 0)
            {
                set.Legs = id;
            }

            this.FullSets.Add(set);
        }
    }

    #endregion

    #region Methods

    public IEnumerable<BardingSet> GetFullSets(SetSortOrder sort_order)
    {
        if (sort_order == SetSortOrder.Alphabetical)
        {
            return this.FullSets.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return this.FullSets;
    }

    public string NameOf(byte barding_id)
    {
        if (!this.bardings.TryGetRow(barding_id, out var barding) ||
            barding.Name.IsEmpty)
        {
            return "None";
        }

        return barding.Name.ExtractText();
    }

    public uint IconOf(byte barding_id, BardingSlot slot)
    {
        if (!this.bardings.TryGetRow(barding_id, out var barding))
        {
            return 0;
        }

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

    public string? FindReasonNotWearable(Outfit outfit)
    {
        foreach (var slot in Enum.GetValues<BardingSlot>())
        {
            var reason = this.FindReasonNotWearable(outfit.PieceFor(slot));
            if (reason != null)
            {
                return reason;
            }
        }

        return null;
    }

    public string? FindReasonNotWearable(byte barding_id)
    {
        if (!Chocobo.Owns(barding_id))
        {
            return $"This character doesn't own {this.NameOf(barding_id)}";
        }

        if (!this.bardings.TryGetRow(barding_id, out var barding))
        {
            return null;
        }

        var grandCompany = barding.GrandCompany;
        if (grandCompany.RowId == 0 ||
            Chocobo.IsInGrandCompany(grandCompany.RowId))
        {
            return null;
        }

        return $"{this.NameOf(barding_id)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
    }

    #endregion
}
