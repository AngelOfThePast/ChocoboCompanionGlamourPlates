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

    public void CopyPiecesFrom(BardingSet other)
    {
        Head = other.Head;
        Body = other.Body;
        Legs = other.Legs;
    }

    public bool HasSamePieces(BardingSet other) =>
        Head == other.Head && Body == other.Body && Legs == other.Legs;

    private bool HasDefaultName =>
        Name.StartsWith(DefaultNameStart) && int.TryParse(Name[DefaultNameStart.Length..], out _);

    public static string DefaultNameFor(int number) => $"{DefaultNameStart}{number}";

    public void ChangeNumber(int number)
    {
        Number = number;
        if (HasDefaultName)
            Name = DefaultNameFor(number);
    }

    public byte PieceFor(BardingSlot slot) => slot switch
    {
        BardingSlot.Head => Head,
        BardingSlot.Body => Body,
        BardingSlot.Legs => Legs,
        _ => throw new ArgumentOutOfRangeException(nameof(slot)),
    };
}
