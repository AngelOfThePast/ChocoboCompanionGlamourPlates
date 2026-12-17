using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Configuration;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

public sealed class Configuration : IPluginConfiguration
{
    #region Fields

    private IDalamudPluginInterface? pluginInterface;

    #endregion

    #region Properties

    public int Version { get; set; } = 1;
    public List<GlamourPlate> Plates { get; set; } = [];
    public Guid? SelectedSetId { get; set; }
    public PlateSortOrder PlateSortOrder { get; set; }
    public SetSortOrder SetSortOrder { get; set; }
    public bool HideDisabledSets { get; set; }
    public List<Guid> HiddenSetIds { get; set; } = [];

    #endregion

    #region Methods

    public static Configuration Load(IDalamudPluginInterface pluginInterface)
    {
        if (pluginInterface.GetPluginConfig() is not Configuration configuration)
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
        return AddPlate(pieces, GlamourPlate.DefaultNameFor(FindNextPlateNumber()));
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

    public void SwapPlateNumber(GlamourPlate plate, int newNumber)
    {
        var allowedNumber = Math.Clamp(newNumber, 1, Plates.Count);
        var plateToSwapWith = Plates.Find(p => p.Number == allowedNumber);
        if (plateToSwapWith == null)
        {
            return;
        }

        var oldNumber = plate.Number;
        plate.ChangeNumber(allowedNumber);
        plateToSwapWith.ChangeNumber(oldNumber);
        Save();
    }

    private int FindNextPlateNumber()
    {
        return Plates.Count + 1;
    }

    private void CloseNumberGaps()
    {
        var number = 1;
        foreach (var plate in Plates.OrderBy(p => p.Number)
                                    .ToList())
        {
            plate.ChangeNumber(number);
            number++;
        }
    }

    #endregion
}
