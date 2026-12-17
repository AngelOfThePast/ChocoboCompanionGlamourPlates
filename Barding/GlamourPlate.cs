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
        this.Id = Guid.NewGuid();
    }

    #endregion

    #region Methods

    public static string DefaultNameFor(int number)
    {
        return $"Chocobo Glamour Plate {number}";
    }

    public void ChangeNumber(int number)
    {
        var hasDefaultName = this.Name == DefaultNameFor(this.Number);
        this.Number = number;
        if (hasDefaultName)
        {
            this.Name = DefaultNameFor(number);
        }
    }

    #endregion
}
