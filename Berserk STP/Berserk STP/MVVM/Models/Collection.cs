using Berserk_STP.MVVM;
using Berserk_STP.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using System.Windows.Data;

namespace Berserk_STP.ScaffoldModels;

public partial class Collection : NotifyPropertyChanged
{
    public Collection()
    {
        collectionType = "Тип";
        name = "Название";
        UserId = 1;
        Cardinstances = new ObservableCollection<Cardinstance>();
        CollectionView = CollectionViewSource.GetDefaultView(Cardinstances);
    }

    public int Id { get; set; }

    private string name;
    public string Name 
    {
        get => name;
        set => SetProperty(ref name, value, () => Name);
    }

    public DateOnly ReleaseDate { get; set; }

    public DateOnly LastEdited { get; set; }

    private string collectionType;
    public string CollectionType 
    { 
        get => collectionType;
        set => SetProperty(ref collectionType, value, () => CollectionType); 
    }

    public int UserId { get; set; }

    [NotMapped]
    private ICollectionView collectionView;
    [NotMapped]
    public ICollectionView CollectionView
    {
        get => collectionView;
        set => SetProperty(ref collectionView, value, () => CollectionView);
    }

    [NotMapped]
    private ObservableCollection<Cardinstance> cardinstances;
    public ObservableCollection<Cardinstance> Cardinstances 
    {
        get => cardinstances;
        set => SetProperty(ref cardinstances, value, () => Cardinstances);
    }

    public virtual User User { get; set; } = null!;

    [NotMapped]
    private Cardinstance selectedCardInstance;
    [NotMapped]
    public Cardinstance SelectedCardInstance
    {
        get { return selectedCardInstance; }
        set { SetProperty(ref selectedCardInstance, value, () => SelectedCardInstance); }
    }

    [NotMapped]
    private int amount;
    [NotMapped]
    public int Amount
    {
        get => Cardinstances.Count;
        set => SetProperty(ref amount, value, () => Amount);
    }

    #region Commands

    #region rads
    [NotMapped]
    private bool rad1;
    [NotMapped]
    public bool Rad1
    {
        get => rad1;
        set => SetProperty(ref rad1, value, () => Rad1);
    }

    [NotMapped]
    private bool rad2;
    [NotMapped]
    public bool Rad2
    {
        get => rad2;
        set => SetProperty(ref rad2, value, () => Rad2);
    }

    [NotMapped]
    private bool rad3;
    [NotMapped]
    public bool Rad3
    {
        get => rad3;
        set => SetProperty(ref rad3, value, () => Rad3);
    }

    [NotMapped]
    private bool rad4;
    [NotMapped]
    public bool Rad4
    {
        get => rad4;
        set => SetProperty(ref rad4, value, () => Rad4);
    }

    [NotMapped]
    private bool rad5;
    [NotMapped]
    public bool Rad5
    {
        get => rad5;
        set => SetProperty(ref rad5, value, () => Rad5);
    }

    [NotMapped]
    private bool rad6;
    [NotMapped]
    public bool Rad6
    {
        get => rad6;
        set => SetProperty(ref rad6, value, () => Rad6);
    }

    [NotMapped]
    private bool rad7;
    [NotMapped]
    public bool Rad7
    {
        get => rad7;
        set => SetProperty(ref rad7, value, () => Rad7);
    }
    #endregion

    [NotMapped]
    private RelayCommand sortCommand;
    [NotMapped]
    public RelayCommand SortCommand
    {
        get { return sortCommand ?? (sortCommand = new RelayCommand(SortExecute)); }
    }

    private void SortExecute()
    {
        collectionView.SortDescriptions.Clear();
        if (Rad1)
            collectionView.SortDescriptions.Add(new SortDescription("IdCardNavigation.ImageId", ListSortDirection.Ascending));
        if (Rad2)
            collectionView.SortDescriptions.Add(new SortDescription("IdCardNavigation.ImageId", ListSortDirection.Descending));
        if (Rad3)
            collectionView.SortDescriptions.Add(new SortDescription("IdCardNavigation.Name", ListSortDirection.Ascending));
    }

    [NotMapped]
    private RelayCommand filterCommand;
    [NotMapped]
    public RelayCommand FilterCommand
    {
        get { return filterCommand ?? (filterCommand = new RelayCommand(FilterExecute)); }
    }

    private void FilterExecute()
    {
        CollectionView.Filter = c =>
        {
            Cardinstance? card = c as Cardinstance;
            
            if (Rad4)
                return card.IdCardNavigation.Rarity.Name == "обычная";
            if (Rad5)
                return card.IdCardNavigation.Rarity.Name == "необычная";
            if (Rad6)
                return card.IdCardNavigation.Rarity.Name == "редкая";
            if (Rad7)
                return card.IdCardNavigation.Rarity.Name == "ультраредкая";

            return false;
        };
    }

    [NotMapped]
    private RelayCommand resetFiltersCommand;
    [NotMapped]
    public RelayCommand ResetFiltersCommand
    {
        get { return resetFiltersCommand ?? (resetFiltersCommand = new RelayCommand(ResetFiltersExecute)); }
    }

    private void ResetFiltersExecute()
    {
        CollectionView.SortDescriptions.Clear();
        CollectionView.Filter = i => true;
    }

    #endregion

    #region Search

        [NotMapped]
    private String search;
    [NotMapped]
    public String Search
    {
        get { return search; }
        set
        {
            SetProperty(ref search, value, () => Search);
            collectionView.Filter = i =>
            {
                Cardinstance card = i as Cardinstance;
                if (card.IdCardNavigation.Name.ToLower().Contains(Search.ToLower()) ||
                    card.IdFaceNavigation.Name.ToLower().Contains(Search.ToLower()) ||
                    card.IdStateNavigation.Name.ToLower().Contains(Search.ToLower()))
                    return true;
                return false;
            };
        }
    }

    #endregion
}
