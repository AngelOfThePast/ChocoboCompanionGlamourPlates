using ChocoboCompanionGlamourPlates.Settings;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class GlamourSelection(Configuration configuration, BardingCatalog bardingCatalog)
{
    public BardingSet? FindCurrent()
    {
        var currentPlate = configuration.Plates.Find(IsCurrent);
        if (currentPlate != null)
        {
            return currentPlate;
        }

        return bardingCatalog.FullSets.Find(IsCurrent);
    }

    public bool IsCurrent(BardingSet set)
    {
        return set.Id == configuration.SelectedSetId;
    }

    public void Select(BardingSet set)
    {
        configuration.SelectedSetId = set.Id;
        configuration.Save();
    }
}
