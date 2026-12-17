using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Game;
using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Plugin.Services;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class BardingCatalog(IDataManager dataManager)
{
    private readonly ExcelSheet<BuddyEquip> bardings = dataManager.GetExcelSheet<BuddyEquip>();
    private List<BardingSet>? fullSets;

    public List<BardingSet> FullSets => fullSets ??= FindFullSets();

    public IEnumerable<BardingSet> GetFullSets(SetSortOrder sortOrder) =>
        sortOrder == SetSortOrder.Alphabetical
            ? FullSets.OrderBy(set => set.Name, StringComparer.CurrentCultureIgnoreCase)
            : FullSets;

    public string NameOf(byte barding)
    {
        var name = bardings.GetRowOrDefault(barding)?.Name.ExtractText();
        return string.IsNullOrEmpty(name) ? "None" : name;
    }

    public string? FindReasonNotWearable(BardingSet set) =>
        FindReasonNotWearable(set.Head) ?? FindReasonNotWearable(set.Body) ?? FindReasonNotWearable(set.Legs);

    public string? FindReasonNotWearable(byte barding)
    {
        if (!Chocobo.Owns(barding))
            return $"This character doesn't own {NameOf(barding)}";
        if (bardings.GetRowOrDefault(barding)?.GrandCompany is not { RowId: not 0 } grandCompany)
            return null;
        if (Chocobo.IsInGrandCompany(grandCompany.RowId))
            return null;
        return $"{NameOf(barding)} is only for this Grand Company: {grandCompany.Value.Name.ExtractText()}";
    }

    private List<BardingSet> FindFullSets() =>
        bardings
            .Where(row => row.RowId is > Chocobo.NoBarding and <= byte.MaxValue && !row.Name.IsEmpty)
            .OrderBy(row => row.Order)
            .Select(row => CreateFullSet((byte)row.RowId))
            .ToList();

    private BardingSet CreateFullSet(byte barding) => new()
    {
        Id = CreatePermanentId(barding),
        Name = NameOf(barding),
        Head = PieceOrNone(barding, BardingSlot.Head),
        Body = PieceOrNone(barding, BardingSlot.Body),
        Legs = PieceOrNone(barding, BardingSlot.Legs),
    };

    // The same barding always gets the same ID, so the chosen set is still known after a restart.
    private static Guid CreatePermanentId(byte barding) => new(barding, 0, 0, new byte[8]);

    private byte PieceOrNone(byte barding, BardingSlot slot) =>
        IconOf(barding, slot) == 0 ? Chocobo.NoBarding : barding;

    public uint IconOf(byte barding, BardingSlot slot)
    {
        if (bardings.GetRowOrDefault(barding) is not { } row)
            return 0;

        return slot switch
        {
            BardingSlot.Head => row.IconHead,
            BardingSlot.Body => row.IconBody,
            BardingSlot.Legs => row.IconLegs,
            _ => throw new ArgumentOutOfRangeException(nameof(slot)),
        };
    }
}
