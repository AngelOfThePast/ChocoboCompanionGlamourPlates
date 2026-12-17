using System.Diagnostics.CodeAnalysis;

namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourSelection
{
    #region Fields

    private readonly Configuration Configuration;
    private readonly BardingCatalog BardingCatalog;

    #endregion

    #region Constructors

    public GlamourSelection(Configuration configuration, BardingCatalog barding_catalog)
    {
        this.Configuration = configuration;
        this.BardingCatalog = barding_catalog;
    }

    #endregion

    #region Methods

    public bool TryFindCurrent([NotNullWhen(true)] out Glamour? glamour)
    {
        glamour = this.Configuration.Plates.Find(this.IsCurrent);
        if (glamour == null)
        {
            glamour = this.BardingCatalog.FullSets.Find(this.IsCurrent);
        }

        return glamour != null;
    }

    public bool IsCurrent(Glamour glamour)
    {
        return glamour.Id == this.Configuration.SelectedGlamourId;
    }

    public void Select(Glamour glamour)
    {
        this.Configuration.SelectedGlamourId = glamour.Id;
        this.Configuration.Save();
    }

    #endregion
}
