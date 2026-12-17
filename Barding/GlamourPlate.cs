using System;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class GlamourPlate : Glamour
{
    private const string DefaultNameStart = "Chocobo Glamour Plate ";

    public GlamourPlate()
    {
        Id = Guid.NewGuid();
    }

    public int Number { get; set; }

    public static string DefaultNameFor(int number)
    {
        return DefaultNameStart + number;
    }

    public void ChangeNumber(int number)
    {
        Number = number;
        if (HasDefaultName())
        {
            Name = DefaultNameFor(number);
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
