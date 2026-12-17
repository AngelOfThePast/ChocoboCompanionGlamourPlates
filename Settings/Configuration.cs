using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Configuration;

namespace ChocoboCompanionGlamourPlates.Settings;

public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public List<BardingSet> Plates { get; set; } = [];
    public Guid? SelectedSetId { get; set; }
    public PlateSortOrder PlateSortOrder { get; set; }
    public SetSortOrder SetSortOrder { get; set; }
    public bool HideDisabledSets { get; set; }
    public List<Guid> HiddenSetIds { get; set; } = [];

    public int FindNextPlateNumber() => Plates.Count + 1;

    public void RemovePlate(BardingSet plate)
    {
        Plates.Remove(plate);
        CloseNumberGaps();
    }

    public void CloseNumberGaps()
    {
        var number = 1;
        foreach (var plate in Plates.OrderBy(plate => plate.Number).ToArray())
            plate.ChangeNumber(number++);
    }

    public void SwapPlateNumber(BardingSet plate, int newNumber)
    {
        var highestNumber = Plates.Count;
        var plateToSwapWith = Plates.Find(other => other.Number == Math.Clamp(newNumber, 1, highestNumber));
        if (plateToSwapWith == null)
            return;

        var oldNumber = plate.Number;
        plate.ChangeNumber(plateToSwapWith.Number);
        plateToSwapWith.ChangeNumber(oldNumber);
    }
}
