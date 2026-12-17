using ChocoboCompanionGlamourPlates.Settings;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class GlamourSelection(Configuration configuration, BardingCatalog bardingCatalog)
{
    public Glamour? FindCurrent()
    {
        var currentPlate = configuration.Plates.Find(IsCurrent);
        if (currentPlate != null)
        {
            return currentPlate;
        }

        return bardingCatalog.FullSets.Find(IsCurrent);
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
}
