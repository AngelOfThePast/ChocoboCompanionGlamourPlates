using ChocoboCompanionGlamourPlates.Barding;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace ChocoboCompanionGlamourPlates.Game;

public static unsafe class Chocobo
{
    public const byte NoBarding = 0;

    public static Outfit ReadWornBarding()
    {
        var worn = UIState.Instance()->Buddy.CompanionInfo.BuddyEquipRowIds;
        return new Outfit
        {
            Head = worn[(int)BardingSlot.Head],
            Body = worn[(int)BardingSlot.Body],
            Legs = worn[(int)BardingSlot.Legs],
        };
    }

    public static bool OwnsAllPieces(Outfit outfit)
    {
        return Owns(outfit.Head) && Owns(outfit.Body) && Owns(outfit.Legs);
    }

    public static bool Owns(byte barding)
    {
        if (barding == NoBarding)
        {
            return true;
        }

        return UIState.Instance()->Buddy.CompanionInfo.IsBuddyEquipUnlocked(barding);
    }

    public static bool IsInGrandCompany(uint grandCompany)
    {
        return PlayerState.Instance()->GrandCompany == grandCompany;
    }
}
