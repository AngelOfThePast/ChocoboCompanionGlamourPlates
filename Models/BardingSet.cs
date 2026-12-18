using System;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingSet : Outfit
{
    #region Constructors

    public BardingSet(byte barding_set_id, string barding_set_name)
    {
        // The same barding set always gets the same ID, so the chosen barding set is still known after a restart.
        this.Id = new Guid(barding_set_id, 0, 0, new byte[8]);
        this.Name = barding_set_name;
    }

    #endregion
}
