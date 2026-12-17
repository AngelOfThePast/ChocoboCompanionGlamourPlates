using System.Diagnostics.CodeAnalysis;

namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourSelection
{
    #region Fields

    private readonly Configuration SavedSettings;
    private readonly BardingCatalog Catalog;

    #endregion

    #region Constructors

    public GlamourSelection(Configuration saved_settings, BardingCatalog catalog)
    {
        this.SavedSettings = saved_settings;
        this.Catalog = catalog;
    }

    #endregion

    #region Methods

    public bool TryFindCurrent([NotNullWhen(true)] out Glamour? glamour)
    {
        glamour = this.SavedSettings.Plates.Find(this.IsCurrent);
        if (glamour == null)
        {
            glamour = this.Catalog.FullSets.Find(this.IsCurrent);
        }

        return glamour != null;
    }

    public bool IsCurrent(Glamour glamour)
    {
        return glamour.Id == this.SavedSettings.SelectedGlamourId;
    }

    public void Select(Glamour glamour)
    {
        this.SavedSettings.SelectedGlamourId = glamour.Id;
        this.SavedSettings.Save();
    }

    #endregion
}
