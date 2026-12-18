using System;

namespace ChocoboCompanionGlamourPlates;

public sealed class GlamourPlate : Outfit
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

    public static string DefaultNameFor(int plate_number)
    {
        return $"Chocobo Glamour Plate {plate_number}";
    }

    public void ChangeNumber(int new_number)
    {
        var hasDefaultName = this.Name == DefaultNameFor(this.Number);
        this.Number = new_number;
        if (hasDefaultName)
        {
            this.Name = DefaultNameFor(new_number);
        }
    }

    #endregion
}
