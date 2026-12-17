using System;

namespace ChocoboCompanionGlamourPlates;

public abstract class Glamour : Outfit
{
    #region Properties

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    #endregion
}
