using System.Diagnostics.CodeAnalysis;

namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourSelection(Configuration configuration, BardingCatalog barding_catalog)
{
    #region Methods

    public bool TryFindCurrent([NotNullWhen(true)] out Glamour? glamour)
    {
        glamour = configuration.Plates.Find(this.IsCurrent);
        if (glamour == null)
        {
            glamour = barding_catalog.FullSets.Find(this.IsCurrent);
        }

        return glamour != null;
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
