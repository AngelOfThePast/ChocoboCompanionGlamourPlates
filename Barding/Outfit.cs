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

    // Replace keeps loading a saved outfit from adding its pieces after the three empty ones.
    [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<byte> Pieces { get; set; } = [Chocobo.NoBarding, Chocobo.NoBarding, Chocobo.NoBarding];

    #endregion

    #region Methods

    public byte PieceFor(BardingSlot slot)
    {
        return this.Pieces[(int)slot];
    }

    public bool HasSamePieces(Outfit other)
    {
        return this.Pieces.SequenceEqual(other.Pieces);
    }

    public void CopyPiecesFrom(Outfit other)
    {
        this.Pieces = [.. other.Pieces];
    }

    #endregion
}
