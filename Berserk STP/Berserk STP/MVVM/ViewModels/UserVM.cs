using Berserk_STP.ScaffoldModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Berserk_STP.MVVM.ViewModels
{
    public class UserVM : NotifyPropertyChanged
    {

        public UserVM()
        {
            collectionVMs = new ObservableCollection<Collection>();

            CollectionsView = CollectionViewSource.GetDefaultView(collectionVMs);
        }

        private ICollectionView collectionsView;
        public ICollectionView CollectionsView
        {
            get => collectionsView;
            set => SetProperty(ref collectionsView, value, () => CollectionsView);
        }

        private ObservableCollection<Collection> collectionVMs;
        public ObservableCollection<Collection> CollectionVMs
        {
            get => collectionVMs;
            set => SetProperty(ref collectionVMs, value, () => CollectionVMs);
        }

        private Collection selectedCollection;
        public Collection SelectedCollection
        {
            get => selectedCollection;
            set => SetProperty(ref selectedCollection, value, () => SelectedCollection);
        }

    }
}
