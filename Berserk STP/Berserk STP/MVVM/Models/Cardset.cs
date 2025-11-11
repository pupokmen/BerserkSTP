using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class Cardset
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int AmountOfCards { get; set; }

    public DateOnly ReleaseDate { get; set; }

    public virtual ICollection<Card> Cards { get; } = new List<Card>();
}
