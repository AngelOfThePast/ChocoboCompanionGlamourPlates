using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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
    public Guid? SelectedGlamourId { get; set; }
    public PlateSortOrder PlateSortOrder { get; set; }
    public SetSortOrder SetSortOrder { get; set; }
    public bool HideDisabledSets { get; set; }
    public List<Guid> HiddenSetIds { get; set; } = [];

    #endregion

    #region Methods

    public static Configuration Load(IDalamudPluginInterface plugin_interface)
    {
        var configuration = (Configuration?)plugin_interface.GetPluginConfig() ?? new Configuration();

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
        var plate = new GlamourPlate { Number = this.FindNextPlateNumber(), Name = name };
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
        if (!this.TryFindPlateNumbered(allowedNumber, out var plateToSwapWith))
        {
            return;
        }

        var oldNumber = plate.Number;
        plate.ChangeNumber(allowedNumber);
        plateToSwapWith.ChangeNumber(oldNumber);
        this.Save();
    }

    public bool TryFindPlate(Guid id, [NotNullWhen(true)] out GlamourPlate? plate)
    {
        plate = this.Plates.Find(p => p.Id == id);
        return plate != null;
    }

    private bool TryFindPlateNumbered(int number, [NotNullWhen(true)] out GlamourPlate? plate)
    {
        plate = this.Plates.Find(p => p.Number == number);
        return plate != null;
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
