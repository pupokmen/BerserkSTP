using System;
using System.Collections.Generic;

namespace Berserk_STP.ScaffoldModels;

public partial class Firstset
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public float Cost { get; set; }

    public int RarityId { get; set; }

    public int SetId { get; set; }

    public int ImageId { get; set; }

    public string Path { get; set; } = null!;

    public string Position { get; set; } = null!;
}