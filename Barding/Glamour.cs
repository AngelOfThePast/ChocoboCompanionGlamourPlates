using System;

namespace ChocoboCompanionGlamourPlates.Barding;

public abstract class Glamour : Outfit
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
