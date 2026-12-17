using System;

namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourPlate : Glamour
{
    #region Properties

    public int Number { get; set; }

    #endregion

    #region Constructors

    public GlamourPlate()
    {
        Id = Guid.NewGuid();
    }

    #endregion

    #region Methods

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

    #endregion
}
