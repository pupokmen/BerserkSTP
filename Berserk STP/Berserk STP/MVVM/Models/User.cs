using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Collection> Collections { get; } = new List<Collection>();
}
