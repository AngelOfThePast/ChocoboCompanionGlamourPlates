using System;

namespace ChocoboCompanionGlamourPlates;

public sealed class Barding : Outfit
{
    #region Constructors

    public Barding(byte barding_id, string barding_name)
    {
        // The same barding always gets the same ID, so the chosen set is still known after a restart.
        this.Id = new Guid(barding_id, 0, 0, new byte[8]);
        this.Name = barding_name;
    }

    #endregion
}
