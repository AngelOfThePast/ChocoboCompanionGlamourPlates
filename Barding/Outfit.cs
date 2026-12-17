using System;

namespace ChocoboCompanionGlamourPlates;

public class Outfit
{
    #region Properties

    public byte Head { get; set; }
    public byte Body { get; set; }
    public byte Legs { get; set; }

    #endregion

    #region Methods

    public byte PieceFor(BardingSlot slot)
    {
        switch (slot)
        {
            case BardingSlot.Head:
                return Head;
            case BardingSlot.Body:
                return Body;
            case BardingSlot.Legs:
                return Legs;
            default:
                throw new ArgumentOutOfRangeException(nameof(slot));
        }
    }

    public bool HasSamePieces(Outfit other)
    {
        return Head == other.Head &&
               Body == other.Body &&
               Legs == other.Legs;
    }

    public void CopyPiecesFrom(Outfit other)
    {
        Head = other.Head;
        Body = other.Body;
        Legs = other.Legs;
    }

    #endregion
}
