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
        foreach (var row in bardings.Where(row => row.RowId != Chocobo.NoBarding && row.RowId <= byte.MaxValue && !row.Name.IsEmpty).OrderBy(row => row.Order))
        {
            var barding = (byte)row.RowId;
            var set = new BardingSet(barding, row.Name.ExtractText());
            if (row.IconHead != 0)
            {
                set.Head = barding;
            }

            if (row.IconBody != 0)
            {
                set.Body = barding;
            }

            if (row.IconLegs != 0)
            {
                set.Legs = barding;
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
            return FullSets.OrderBy(set => set.Name, StringComparer.CurrentCultureIgnoreCase);
        }

        return FullSets;
    }

    public string NameOf(byte barding)
    {
        if (!bardings.TryGetRow(barding, out var row) || row.Name.IsEmpty)
        {
            return "None";
        }

        return row.Name.ExtractText();
    }

    public uint IconOf(byte barding, BardingSlot slot)
    {
        if (!bardings.TryGetRow(barding, out var row))
        {
            return 0;
        }

        switch (slot)
        {
            case BardingSlot.Head:
                return row.IconHead;
            case BardingSlot.Body:
                return row.IconBody;
            case BardingSlot.Legs:
                return row.IconLegs;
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

    public string? FindReasonNotWearable(byte barding)
    {
        if (!Chocobo.Owns(barding))
        {
            return $"This character doesn't own {NameOf(barding)}";
        }

        if (!bardings.TryGetRow(barding, out var row))
        {
            return null;
        }

        var grandCompany = row.GrandCompany;
        if (grandCompany.RowId == 0 || Chocobo.IsInGrandCompany(grandCompany.RowId))
        {
            return null;
        }

        return $"{NameOf(barding)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
    }

    #endregion
}
