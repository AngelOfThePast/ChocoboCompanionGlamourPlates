using System;
using System.Collections.Generic;
using System.Linq;
using ChocoboCompanionGlamourPlates.Barding;
using Dalamud.Configuration;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Settings;

public sealed class Configuration : IPluginConfiguration
{
    private IDalamudPluginInterface? pluginInterface;

    public int Version { get; set; } = 1;
    public List<BardingSet> Plates { get; set; } = [];
    public Guid? SelectedSetId { get; set; }
    public PlateSortOrder PlateSortOrder { get; set; }
    public SetSortOrder SetSortOrder { get; set; }
    public bool HideDisabledSets { get; set; }
    public List<Guid> HiddenSetIds { get; set; } = [];

    public static Configuration Load(IDalamudPluginInterface pluginInterface)
    {
        var configuration = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        configuration.pluginInterface = pluginInterface;
        configuration.CloseNumberGaps();
        return configuration;
    }

    public void Save() => pluginInterface?.SavePluginConfig(this);

    public BardingSet AddPlate(BardingSet pieces, string? name = null)
    {
        var number = Plates.Count + 1;
        var plate = new BardingSet { Number = number, Name = name ?? BardingSet.DefaultNameFor(number) };
        plate.CopyPiecesFrom(pieces);
        Plates.Add(plate);
        Save();
        return plate;
    }

    public void RemovePlate(BardingSet plate)
    {
        Plates.Remove(plate);
        CloseNumberGaps();
        Save();
    }

    public void RenamePlate(BardingSet plate, string name)
    {
        plate.Name = name;
        Save();
    }

    public void UpdatePlate(BardingSet plate, BardingSet pieces)
    {
        plate.CopyPiecesFrom(pieces);
        Save();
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
        Save();
    }

    public void SelectSet(BardingSet set)
    {
        SelectedSetId = set.Id;
        Save();
    }

    public void HideSet(BardingSet set)
    {
        HiddenSetIds.Add(set.Id);
        Save();
    }

    public void ShowSet(BardingSet set)
    {
        HiddenSetIds.Remove(set.Id);
        Save();
    }

    private void CloseNumberGaps()
    {
        var number = 1;
        foreach (var plate in Plates.OrderBy(plate => plate.Number).ToArray())
            plate.ChangeNumber(number++);
    }
}
