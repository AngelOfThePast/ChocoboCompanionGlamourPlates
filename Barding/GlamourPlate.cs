using System;

namespace ChocoboCompanionGlamourPlates.Barding;

public sealed class GlamourPlate : Glamour
{
    public GlamourPlate()
    {
        Id = Guid.NewGuid();
    }

    public int Number { get; set; }

    public static string DefaultNameFor(int number)
    {
        return $"Chocobo Glamour Plate {number}";
    }

    public void ChangeNumber(int number)
    {
        var hasDefaultName = Name == DefaultNameFor(Number);
        Number = number;
        if (hasDefaultName)
        {
            Name = DefaultNameFor(number);
        }
    }
}
