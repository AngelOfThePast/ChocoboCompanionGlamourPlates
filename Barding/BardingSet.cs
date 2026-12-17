using System;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class BardingSet
{
    private const string DefaultNameStart = "Chocobo Glamour Plate ";

    public Guid Id { get; set; } = Guid.NewGuid();
    public int Number { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte Head { get; set; }
    public byte Body { get; set; }
    public byte Legs { get; set; }

    public static string DefaultNameFor(int number)
    {
        return DefaultNameStart + number;
    }

    public void CopyPiecesFrom(BardingSet other)
    {
        Head = other.Head;
        Body = other.Body;
        Legs = other.Legs;
    }

    public bool HasSamePieces(BardingSet other)
    {
        return Head == other.Head && Body == other.Body && Legs == other.Legs;
    }

    public void ChangeNumber(int number)
    {
        Number = number;
        if (HasDefaultName())
        {
            Name = DefaultNameFor(number);
        }
    }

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

    private bool HasDefaultName()
    {
        if (!Name.StartsWith(DefaultNameStart))
        {
            return false;
        }

        var restOfName = Name.Substring(DefaultNameStart.Length);
        return int.TryParse(restOfName, out _);
    }
}
