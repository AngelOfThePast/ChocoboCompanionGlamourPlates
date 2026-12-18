using System.Linq;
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
        return new Outfit { Pieces = [.. worn] };
    }

    public static bool OwnsAllPieces(Outfit outfit)
    {
        return outfit.Pieces.All(p => Owns(p));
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
