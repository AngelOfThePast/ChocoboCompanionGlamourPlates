using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace ChocoboCompanionGlamourPlates;

public class Outfit
{
    #region Properties

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Replace keeps loading a saved outfit from adding its bardings after the three empty ones.
    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<byte> Bardings { get; set; } = [Chocobo.NoBarding, Chocobo.NoBarding, Chocobo.NoBarding];

    #endregion

    #region Methods

    public byte BardingFor(BardingSlot slot)
    {
        return this.Bardings[(int)slot];
    }

    public bool HasSameBardings(Outfit other_outfit)
    {
        return this.Bardings.SequenceEqual(other_outfit.Bardings);
    }

    public void CopyBardingsFrom(Outfit other_outfit)
    {
        this.Bardings = [.. other_outfit.Bardings];
    }

    #endregion
}
