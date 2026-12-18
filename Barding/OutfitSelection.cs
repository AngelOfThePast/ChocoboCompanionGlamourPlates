using System.Diagnostics.CodeAnalysis;

namespace ChocoboCompanionGlamourPlates;

public sealed class OutfitSelection
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Constructors

    public OutfitSelection(Configuration saved_settings, BardingCatalog catalog)
    {
        this.SavedSettings = saved_settings;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    public bool TryFindCurrent([NotNullWhen(true)] out Outfit? outfit)
    {
        outfit = this.SavedSettings.Plates.Find(this.IsCurrent);
        if (outfit == null)
        {
            outfit = this.Catalog.AllBardingSets.Find(this.IsCurrent);
        }

        return outfit != null;
    }

    public bool IsCurrent(Outfit outfit)
    {
        return outfit.Id == this.SavedSettings.SelectedOutfitId;
    }

    public void Select(Outfit outfit)
    {
        this.SavedSettings.SelectedOutfitId = outfit.Id;
        this.SavedSettings.Save();
    }

    #endregion
}
