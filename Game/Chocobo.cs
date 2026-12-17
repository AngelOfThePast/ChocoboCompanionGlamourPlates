using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace ChocoboCompanionGlamourPlates;

public static unsafe class Chocobo
{
    #region Fields

    public const byte NoBarding = 0;

    #endregion

    #region Methods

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
        return Owns(outfit.Head) &&
               Owns(outfit.Body) &&
               Owns(outfit.Legs);
    }

    public static bool Owns(byte barding)
    {
        if (barding == NoBarding)
        {
            return true;
        }

        return UIState.Instance()->Buddy.CompanionInfo.IsBuddyEquipUnlocked(barding);
    }

    public static bool IsInGrandCompany(uint grand_company)
    {
        return PlayerState.Instance()->GrandCompany == grand_company;
    }

    #endregion
}
