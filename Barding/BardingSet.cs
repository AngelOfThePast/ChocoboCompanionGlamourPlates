using System;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class BardingSet : Glamour
{
    public BardingSet(byte barding, string name)
    {
        Id = CreatePermanentId(barding);
        Name = name;
    }

    // The same barding always gets the same ID, so the chosen set is still known after a restart.
    private static Guid CreatePermanentId(byte barding)
    {
        return new Guid(barding, 0, 0, new byte[8]);
    }
}
