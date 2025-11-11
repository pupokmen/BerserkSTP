using Berserk_STP.MVVM;
using Berserk_STP.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Intrinsics.X86;

namespace Berserk_STP.ScaffoldModels;

public partial class Cardinstance : NotifyPropertyChanged
{
    public Cardinstance() { }
    public Cardinstance(Card card, Face face, State state)
    { 
        this.IdCardNavigation = card;
        this.IdFaceNavigation = face;
        this.IdStateNavigation = state;
        this.cost = 1;
    }

    public int Id { get; set; }

    private int cost;
    public int Count 
    { 
        get => cost;
        set => SetProperty(ref cost, value, () => Count); 
    }

    public int IdState { get; set; }

    public int? IdFace { get; set; }

    public int IdCard { get; set; }

    public int IdCollection { get; set; }

    private Card card;
    public Card IdCardNavigation
    {
        get => card;
        set => SetProperty(ref card, value, () => IdCardNavigation);
    }

    public Collection IdCollectionNavigation { get; set; } = null!;

    [NotMapped]
    private Face face;
    public Face IdFaceNavigation 
    { 
        get => face; 
        set => SetProperty(ref face, value, () => IdFaceNavigation); 
    }

    [NotMapped]
    private State state;
    public State IdStateNavigation 
    { 
        get => state; 
        set => SetProperty(ref state, value, () => IdStateNavigation); 
    }

    #region Commands

    [NotMapped]
    private RelayCommand increaseCountCommand;
    public RelayCommand IncreaseCountCommand
    {
        get { return increaseCountCommand ?? (increaseCountCommand = new RelayCommand(IncreaseCountExecute)); }
    }

    private void IncreaseCountExecute()
    {
        this.Count++;
    }

    [NotMapped]
    private RelayCommand decreaseCountCommand;
    public RelayCommand DecreaseCountCommand
    {
        get { return decreaseCountCommand ?? (decreaseCountCommand = new RelayCommand(DecreaseCountExecute)); }
    }

    private void DecreaseCountExecute()
    {
        if (this.Count > 0)
            this.Count--;
    }

    #endregion
}