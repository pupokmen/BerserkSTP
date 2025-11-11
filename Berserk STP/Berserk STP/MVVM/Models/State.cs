using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class State
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public float Modificator { get; set; }

    public ICollection<Cardinstance> Cardinstances { get; set; } = new List<Cardinstance>();
}