using System;

namespace ChocoboCompanionGlamourPlates;

public sealed class BardingSet : Glamour
{
    #region Constructors

    public BardingSet(byte barding, string name)
    {
        // The same barding always gets the same ID, so the chosen set is still known after a restart.
        Id = new Guid(barding, 0, 0, new byte[8]);
        Name = name;
    }

    #endregion
}
