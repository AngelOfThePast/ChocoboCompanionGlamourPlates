using ChocoboCompanionGlamourPlates.Barding;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace ChocoboCompanionGlamourPlates.Game;

public static unsafe class Chocobo
{
    public const byte NoBarding = 0;

    public static BardingSet ReadWornBarding()
    {
        var worn = UIState.Instance()->Buddy.CompanionInfo.BuddyEquipRowIds;
        return new BardingSet
        {
            Head = worn[(int)BardingSlot.Head],
            Body = worn[(int)BardingSlot.Body],
            Legs = worn[(int)BardingSlot.Legs],
        };
    }

    public static bool OwnsAllPieces(BardingSet set) =>
        Owns(set.Head) && Owns(set.Body) && Owns(set.Legs);

    public static bool IsInGrandCompany(uint grandCompany) =>
        PlayerState.Instance()->GrandCompany == grandCompany;

    public static bool Owns(byte barding) =>
        barding == NoBarding || UIState.Instance()->Buddy.CompanionInfo.IsBuddyEquipUnlocked(barding);
}
