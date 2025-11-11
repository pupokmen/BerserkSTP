using Berserk_STP.MVVM;
using Berserk_STP.MVVM.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media.Imaging;

namespace Berserk_STP.ScaffoldModels;

public partial class Card : NotifyPropertyChanged
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public float Cost { get; set; }

    public int RarityId { get; set; }

    public int SetId { get; set; }

    public int ImageId { get; set; }

    public string Path { get; set; } = null!;

    public string Position { get; set; } = null!;

    public virtual ICollection<Cardinstance> Cardinstances { get; } = new List<Cardinstance>();

    public virtual Rarity Rarity { get; set; } = null!;

    public virtual Cardset Set { get; set; } = null!;

    public CroppedBitmap CroppedBitmap
    {
        get => CardCropper.Crop(this.Position, this.Path);
    }
}
