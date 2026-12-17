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
                return this.Head;
            case BardingSlot.Body:
                return this.Body;
            case BardingSlot.Legs:
                return this.Legs;
            default:
                throw new ArgumentOutOfRangeException(nameof(slot));
        }
    }

    public bool HasSamePieces(Outfit other)
    {
        return this.Head == other.Head &&
               this.Body == other.Body &&
               this.Legs == other.Legs;
    }

    public void CopyPiecesFrom(Outfit other)
    {
        this.Head = other.Head;
        this.Body = other.Body;
        this.Legs = other.Legs;
    }

    #endregion
}
