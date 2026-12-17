namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourSelection(Configuration configuration, BardingCatalog barding_catalog)
{
    #region Methods

    public Glamour? FindCurrent()
    {
        var currentPlate = configuration.Plates.Find(this.IsCurrent);
        if (currentPlate != null)
        {
            return currentPlate;
        }

        return barding_catalog.FullSets.Find(this.IsCurrent);
    }

    public bool IsCurrent(Glamour glamour)
    {
        return glamour.Id == configuration.SelectedSetId;
    }

    public void Select(Glamour glamour)
    {
        configuration.SelectedSetId = glamour.Id;
        configuration.Save();
    }

    #endregion
}
