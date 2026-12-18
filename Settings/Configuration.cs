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
    public Guid? SelectedOutfitId { get; set; }
    public PlateSortOrder PlateOrder { get; set; }
    public BardingSetSortOrder BardingSetOrder { get; set; }
    public bool HideDisabledBardingSets { get; set; }
    public List<Guid> HiddenBardingSetIds { get; set; } = [];

    #endregion

    #region Methods

    public static Configuration Load(IDalamudPluginInterface plugin_interface)
    {
        var savedSettings = (Configuration?)plugin_interface.GetPluginConfig() ?? new Configuration();

        savedSettings.PluginInterface = plugin_interface;
        savedSettings.CloseNumberGaps();
        return savedSettings;
    }

    public void Save()
    {
        this.PluginInterface?.SavePluginConfig(this);
    }

    public GlamourPlate AddPlate(Outfit outfit)
    {
        return this.AddPlate(outfit, GlamourPlate.DefaultNameFor(this.Plates.Count + 1));
    }

    public GlamourPlate AddPlate(Outfit outfit, string plate_name)
    {
        var plate = new GlamourPlate { Number = this.Plates.Count + 1, Name = plate_name };
        plate.CopyBardingsFrom(outfit);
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
        if (this.TryFindPlateNumbered(allowedNumber, out var plateToSwapWith))
        {
            var oldNumber = plate.Number;
            plate.ChangeNumber(allowedNumber);
            plateToSwapWith.ChangeNumber(oldNumber);
            this.Save();
        }
    }

    public bool TryFindPlate(Guid plate_id, [NotNullWhen(true)] out GlamourPlate? plate)
    {
        plate = this.Plates.Find(p => p.Id == plate_id);
        return plate != null;
    }

    private bool TryFindPlateNumbered(int plate_number, [NotNullWhen(true)] out GlamourPlate? plate)
    {
        plate = this.Plates.Find(p => p.Number == plate_number);
        return plate != null;
    }

    private void CloseNumberGaps()
    {
        var nextPlateNumber = 1;
        foreach (var plate in this.Plates.OrderBy(p => p.Number)
                                         .ToList())
        {
            plate.ChangeNumber(nextPlateNumber);
            nextPlateNumber++;
        }
    }

    #endregion
}
