using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class Face
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public float Modificator { get; set; }

    public virtual ICollection<Cardinstance> Cardinstances { get; } = new List<Cardinstance>();
}
