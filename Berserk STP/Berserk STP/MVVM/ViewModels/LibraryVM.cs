using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Azure.Core;
using Berserk_STP.ScaffoldModels;

namespace Berserk_STP.MVVM.ViewModels
{
    public class LibraryVM : NotifyPropertyChanged
    {

        public LibraryVM()
        {
            cardVMs = new ObservableCollection<Card>();

            LibraryView = CollectionViewSource.GetDefaultView(cardVMs);
        }

        private ICollectionView libraryView;
        public ICollectionView LibraryView
        {
            get => libraryView;
            set => SetProperty(ref libraryView, value, () => LibraryView);
        }

        private ObservableCollection<Card> cardVMs;
        public ObservableCollection<Card> CardVMs
        {
            get => cardVMs;
            set => SetProperty(ref cardVMs, value, () => CardVMs);
        }

        private Card selectedCard;
        public Card SelectedCard
        {
            get => selectedCard;
            set => SetProperty(ref selectedCard, value, () => SelectedCard);
        }

        #region Commands

        #region rads
        private bool rad1;
        public bool Rad1
        {
            get => rad1;
            set => SetProperty(ref rad1, value, () => Rad1);
        }

        private bool rad2;
        public bool Rad2
        {
            get => rad2;
            set => SetProperty(ref rad2, value, () => Rad2);
        }

        private bool rad3;
        public bool Rad3
        {
            get => rad3;
            set => SetProperty(ref rad3, value, () => Rad3);
        }

        private bool rad4;
        public bool Rad4
        {
            get => rad4;
            set => SetProperty(ref rad4, value, () => Rad4);
        }

        private bool rad5;
        public bool Rad5
        {
            get => rad5;
            set => SetProperty(ref rad5, value, () => Rad5);
        }

        private bool rad6;
        public bool Rad6
        {
            get => rad6;
            set => SetProperty(ref rad6, value, () => Rad6);
        }

        private bool rad7;
        public bool Rad7
        {
            get => rad7;
            set => SetProperty(ref rad7, value, () => Rad7);
        }

        private bool rad8;
        public bool Rad8
        {
            get => rad8;
            set => SetProperty(ref rad8, value, () => Rad8);
        }

        private bool rad9;
        public bool Rad9
        {
            get => rad9;
            set => SetProperty(ref rad9, value, () => Rad9);
        }

        private bool rad10;
        public bool Rad10
        {
            get => rad10;
            set => SetProperty(ref rad10, value, () => Rad10);
        }
        #endregion

        private RelayCommand sortCommand;
        public RelayCommand SortCommand
        {
            get { return sortCommand ?? (sortCommand = new RelayCommand(SortExecute)); }
        }

        private void SortExecute()
        {
            libraryView.SortDescriptions.Clear();
            if (Rad1)
                libraryView.SortDescriptions.Add(new SortDescription("ImageId", ListSortDirection.Ascending));
            if (Rad2)
                libraryView.SortDescriptions.Add(new SortDescription("ImageId", ListSortDirection.Descending));
            if (Rad3)
                libraryView.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
        }

        private RelayCommand filterCommand;
        public RelayCommand FilterCommand
        {
            get { return filterCommand ?? (filterCommand = new RelayCommand(FilterExecute)); }
        }

        private void FilterExecute()
        {
            LibraryView.Filter = c =>
            {
                Card? card = c as Card;
                if (Rad8 || Rad9 || Rad10)
                    return false;
                if (Rad4)
                    return card.Rarity.Name == "обычная";
                if (Rad5)
                    return card.Rarity.Name == "необычная";
                if (Rad6)
                    return card.Rarity.Name == "редкая";
                if (Rad7)
                    return card.Rarity.Name == "ультраредкая";
                
                return true;
            };
        }

        private RelayCommand resetFiltersCommand;
        public RelayCommand ResetFiltersCommand
        {
            get { return resetFiltersCommand ?? (resetFiltersCommand = new RelayCommand(ResetFiltersExecute)); }
        }

        private void ResetFiltersExecute()
        {
            LibraryView.SortDescriptions.Clear();
            LibraryView.Filter = i => true;
        }

        #endregion

        #region Search

        private String search;
        public String Search
        {
            get { return search; }
            set
            {
                SetProperty(ref search, value, () => Search);
                LibraryView.Filter = c =>
                {
                    Card? card = c as Card;
                    if (card.Name.ToLower().Contains(Search.ToLower()))
                        return true;
                    return false;
                };
            }
        }

        #endregion
    }
}   