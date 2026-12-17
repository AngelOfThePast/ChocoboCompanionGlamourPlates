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

    public BardingCatalog(IDataManager dataManager)
    {
        bardings = dataManager.GetExcelSheet<BuddyEquip>();
        foreach (var barding in bardings.Where(b => b.RowId != Chocobo.NoBarding &&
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

            FullSets.Add(set);
        }
    }

    #endregion

    #region Methods

    public IEnumerable<BardingSet> GetFullSets(SetSortOrder sortOrder)
    {
        if (sortOrder == SetSortOrder.Alphabetical)
        {
            return FullSets.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return FullSets;
    }

    public string NameOf(byte bardingId)
    {
        if (!bardings.TryGetRow(bardingId, out var barding) ||
            barding.Name.IsEmpty)
        {
            return "None";
        }

        return barding.Name.ExtractText();
    }

    public uint IconOf(byte bardingId, BardingSlot slot)
    {
        if (!bardings.TryGetRow(bardingId, out var barding))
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
            var reason = FindReasonNotWearable(outfit.PieceFor(slot));
            if (reason != null)
            {
                return reason;
            }
        }

        return null;
    }

    public string? FindReasonNotWearable(byte bardingId)
    {
        if (!Chocobo.Owns(bardingId))
        {
            return $"This character doesn't own {NameOf(bardingId)}";
        }

        if (!bardings.TryGetRow(bardingId, out var barding))
        {
            return null;
        }

        var grandCompany = barding.GrandCompany;
        if (grandCompany.RowId == 0 ||
            Chocobo.IsInGrandCompany(grandCompany.RowId))
        {
            return null;
        }

        return $"{NameOf(bardingId)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
    }

    #endregion
}
