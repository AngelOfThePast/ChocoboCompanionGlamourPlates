using System;
using System.Collections.Generic;
using System.Linq;
using Dalamud.Configuration;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates;

public sealed class Configuration : IPluginConfiguration
{
    #region Fields

    private IDalamudPluginInterface? PluginInterface;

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

    public static Configuration Load(IDalamudPluginInterface plugin_interface)
    {
        if (plugin_interface.GetPluginConfig() is not Configuration configuration)
        {
            configuration = new Configuration();
        }

        configuration.PluginInterface = plugin_interface;
        configuration.CloseNumberGaps();
        return configuration;
    }

    public void Save()
    {
        this.PluginInterface?.SavePluginConfig(this);
    }

    public GlamourPlate AddPlate(Outfit pieces)
    {
        return this.AddPlate(pieces, GlamourPlate.DefaultNameFor(this.FindNextPlateNumber()));
    }

    public GlamourPlate AddPlate(Outfit pieces, string name)
    {
        var plate = new GlamourPlate();
        plate.Number = this.FindNextPlateNumber();
        plate.Name = name;
        plate.CopyPiecesFrom(pieces);
        this.Plates.Add(plate);
        this.Save();
        return plate;
    }

    public void RemovePlate(GlamourPlate plate)
    {
        this.Plates.Remove(plate);
        this.CloseNumberGaps();
        this.Save();
    }

    public void SwapPlateNumber(GlamourPlate plate, int new_number)
    {
        var allowedNumber = Math.Clamp(new_number, 1, this.Plates.Count);
        var plateToSwapWith = this.Plates.Find(p => p.Number == allowedNumber);
        if (plateToSwapWith == null)
        {
            return;
        }

        var oldNumber = plate.Number;
        plate.ChangeNumber(allowedNumber);
        plateToSwapWith.ChangeNumber(oldNumber);
        this.Save();
    }

    private int FindNextPlateNumber()
    {
        return this.Plates.Count + 1;
    }

    private void CloseNumberGaps()
    {
        var number = 1;
        foreach (var plate in this.Plates.OrderBy(p => p.Number)
                                         .ToList())
        {
            plate.ChangeNumber(number);
            number++;
        }
    }

    #endregion
}
