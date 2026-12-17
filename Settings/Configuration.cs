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
    public List<GlamourPlate> Plates { get; set; } = [];
    public Guid? SelectedSetId { get; set; }
    public PlateSortOrder PlateSortOrder { get; set; }
    public SetSortOrder SetSortOrder { get; set; }
    public bool HideDisabledSets { get; set; }
    public List<Guid> HiddenSetIds { get; set; } = [];

    public static Configuration Load(IDalamudPluginInterface pluginInterface)
    {
        var configuration = pluginInterface.GetPluginConfig() as Configuration;
        if (configuration == null)
        {
            configuration = new Configuration();
        }

        configuration.pluginInterface = pluginInterface;
        configuration.CloseNumberGaps();
        return configuration;
    }

    public void Save()
    {
        pluginInterface?.SavePluginConfig(this);
    }

    public GlamourPlate AddPlate(Outfit pieces)
    {
        var defaultName = GlamourPlate.DefaultNameFor(FindNextPlateNumber());
        return AddPlate(pieces, defaultName);
    }

    public GlamourPlate AddPlate(Outfit pieces, string name)
    {
        var plate = new GlamourPlate();
        plate.Number = FindNextPlateNumber();
        plate.Name = name;
        plate.CopyPiecesFrom(pieces);
        Plates.Add(plate);
        Save();
        return plate;
    }

    public void RemovePlate(GlamourPlate plate)
    {
        Plates.Remove(plate);
        CloseNumberGaps();
        Save();
    }

    public void RenamePlate(GlamourPlate plate, string name)
    {
        plate.Name = name;
        Save();
    }

    public void UpdatePlate(GlamourPlate plate, Outfit pieces)
    {
        plate.CopyPiecesFrom(pieces);
        Save();
    }

    public void SwapPlateNumber(GlamourPlate plate, int newNumber)
    {
        var highestNumber = Plates.Count;
        var allowedNumber = Math.Clamp(newNumber, 1, highestNumber);
        var plateToSwapWith = Plates.Find(other => other.Number == allowedNumber);
        if (plateToSwapWith == null)
        {
            return;
        }

        var oldNumber = plate.Number;
        plate.ChangeNumber(allowedNumber);
        plateToSwapWith.ChangeNumber(oldNumber);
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

    private int FindNextPlateNumber()
    {
        return Plates.Count + 1;
    }

    private void CloseNumberGaps()
    {
        var number = 1;
        foreach (var plate in Plates.OrderBy(plate => plate.Number).ToList())
        {
            plate.ChangeNumber(number);
            number++;
        }
    }
}
