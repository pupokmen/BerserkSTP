using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class Rarity
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Card> Cards { get; } = new List<Card>();
}
