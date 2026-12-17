using ChocoboCompanionGlamourPlates.Settings;
using Dalamud.Plugin;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class GlamourSelection(Configuration configuration, BardingCatalog bardingCatalog, IDalamudPluginInterface pluginInterface)
{
    public BardingSet? Current => configuration.Plates.Find(IsCurrent) ?? bardingCatalog.FullSets.Find(IsCurrent);

    public bool IsCurrent(BardingSet set) => set.Id == configuration.SelectedSetId;

    public void Select(BardingSet set)
    {
        configuration.SelectedSetId = set.Id;
        pluginInterface.SavePluginConfig(configuration);
    }
}
