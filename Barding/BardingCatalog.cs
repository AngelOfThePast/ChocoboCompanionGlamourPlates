using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class BardingCatalog
{
    private readonly ExcelSheet<BuddyEquip> bardings;

    public BardingCatalog(IDataManager dataManager)
    {
        bardings = dataManager.GetExcelSheet<BuddyEquip>();
        FullSets = FindFullSets();
    }

    public List<BardingSet> FullSets { get; }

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
        var name = bardings.GetRowOrDefault(barding)?.Name.ExtractText();
        if (string.IsNullOrEmpty(name))
        {
            return "None";
        }

        return name;
    }

    public uint IconOf(byte barding, BardingSlot slot)
    {
        var row = bardings.GetRowOrDefault(barding);
        if (row == null)
        {
            return 0;
        }

        switch (slot)
        {
            case BardingSlot.Head:
                return row.Value.IconHead;
            case BardingSlot.Body:
                return row.Value.IconBody;
            case BardingSlot.Legs:
                return row.Value.IconLegs;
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

        var row = bardings.GetRowOrDefault(barding);
        if (row == null)
        {
            return null;
        }

        var grandCompany = row.Value.GrandCompany;
        var isForEveryone = grandCompany.RowId == 0;
        if (isForEveryone || Chocobo.IsInGrandCompany(grandCompany.RowId))
        {
            return null;
        }

        return $"{NameOf(barding)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
    }

    private List<BardingSet> FindFullSets()
    {
        var sets = new List<BardingSet>();
        foreach (var row in bardings.OrderBy(row => row.Order))
        {
            if (IsRealBarding(row))
            {
                sets.Add(CreateFullSet((byte)row.RowId));
            }
        }

        return sets;
    }

    private static bool IsRealBarding(BuddyEquip row)
    {
        return row.RowId != Chocobo.NoBarding && row.RowId <= byte.MaxValue && !row.Name.IsEmpty;
    }

    private BardingSet CreateFullSet(byte barding)
    {
        return new BardingSet(barding, NameOf(barding))
        {
            Head = PieceOrNone(barding, BardingSlot.Head),
            Body = PieceOrNone(barding, BardingSlot.Body),
            Legs = PieceOrNone(barding, BardingSlot.Legs),
        };
    }

    private byte PieceOrNone(byte barding, BardingSlot slot)
    {
        var hasPiece = IconOf(barding, slot) != 0;
        if (hasPiece)
        {
            return barding;
        }

        return Chocobo.NoBarding;
    }
}
