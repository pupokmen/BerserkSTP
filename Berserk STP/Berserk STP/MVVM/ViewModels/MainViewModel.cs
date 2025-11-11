using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using Berserk_STP.ScaffoldModels;

namespace Berserk_STP.MVVM.ViewModels
{
    public class MainViewModel : NotifyPropertyChanged
    {
        public MainViewModel()
        {
            libraryVM = new LibraryVM();
            collectionVMs = new ObservableCollection<Collection>();
            states = new ObservableCollection<State>();
            faces = new ObservableCollection<Face>();

            CollectionsView = CollectionViewSource.GetDefaultView(collectionVMs);
            StatesView = CollectionViewSource.GetDefaultView(states);
            FacesView = CollectionViewSource.GetDefaultView(faces);
        }

        private LibraryVM libraryVM;
        public LibraryVM LibraryVM
        {
            get { return libraryVM; }
            set { SetProperty(ref libraryVM, value, () => LibraryVM); }
        }

        private Collection selectedCollection;
        public Collection SelectedCollection
        {
            get { return selectedCollection; }
            set { SetProperty(ref selectedCollection, value, () => SelectedCollection); }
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
            get { return collectionVMs; }
            set { SetProperty(ref collectionVMs, value, () => CollectionVMs); }
        }

        private State selectedState;
        public State SelectedState
        {
            get => selectedState;
            set => SetProperty(ref selectedState, value, () => SelectedState);
        }

        private ObservableCollection<State> states;
        public ObservableCollection<State> States
        {
            get => states;
            set => SetProperty(ref states, value, () => States);
        }

        private ICollectionView statesView;
        public ICollectionView StatesView
        {
            get => statesView;
            set => SetProperty(ref statesView, value, () => StatesView);
        }

        private Face selectedFace;
        public Face SelectedFace
        {
            get => selectedFace;
            set => SetProperty(ref selectedFace, value, () => SelectedFace);
        }

        private ObservableCollection<Face> faces;
        public ObservableCollection<Face> Faces
        {
            get => faces;
            set => SetProperty(ref faces, value, () => Faces);
        }

        private ICollectionView facesView;
        public ICollectionView FacesView
        {
            get => facesView;
            set => SetProperty(ref facesView, value, () => FacesView);
        }

        #region Commands

        private RelayCommand addStateCommand;
        public RelayCommand AddStateCommand
        {
            get { return addStateCommand ?? (addStateCommand = new RelayCommand(AddStateExecute)); }
        }

        private void AddStateExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                var State = new State()
                {
                    Id = db.States.Max(s => s.Id) + 1,
                    Name = "Введите название",
                    Modificator = 1
                };
                this.States.Add(State);

                db.States.Add(State);
                db.SaveChanges();
            }
        }

        private RelayCommand deleteStateCommand;
        public RelayCommand DeleteStateCommand
        {
            get { return deleteStateCommand ?? (deleteStateCommand = new RelayCommand(DeleteStateExecute)); }
        }

        private void DeleteStateExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.States.Remove(SelectedState);
                db.SaveChanges();
            }

            this.States.Remove(SelectedState);
            this.StatesView.Refresh();
        }

        private RelayCommand addFaceCommand;
        public RelayCommand AddFaceCommand
        {
            get { return addFaceCommand ?? (addFaceCommand = new RelayCommand(AddFaceExecute)); }
        }

        private void AddFaceExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                var Face = new Face()
                {
                    Id = db.States.Max(s => s.Id) + 1,
                    Name = "Введите название",
                    Modificator = 1
                };
                this.Faces.Add(Face);

                db.Faces.Add(Face);
                db.SaveChanges();
            }
        }

        private RelayCommand deleteFaceCommand;
        public RelayCommand DeleteFaceCommand
        {
            get { return deleteFaceCommand ?? (deleteFaceCommand = new RelayCommand(DeleteFaceExecute)); }
        }

        private void DeleteFaceExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.Faces.Remove(SelectedFace);
                db.SaveChanges();
            }

            this.Faces.Remove(SelectedFace);
            this.FacesView.Refresh();
        }

        private RelayCommand addCollectionCommand;
        public RelayCommand AddCollectionCommand
        {
            get { return addCollectionCommand ?? (addCollectionCommand = new RelayCommand(AddCollectionExecute)); }
        }

        private void AddCollectionExecute()
        {
            var collection = new Collection();
            this.CollectionVMs.Add(collection);

            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.Collections.Add(collection);
                db.SaveChanges();
            }
        }

        private RelayCommand deleteCollectionCommand;
        public RelayCommand DeleteCollectionCommand
        {
            get { return deleteCollectionCommand ?? (deleteCollectionCommand = new RelayCommand(DeleteCollectionExecute)); }
        }

        private void DeleteCollectionExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.Collections.Remove(this.SelectedCollection);
                db.SaveChanges();
            }

            collectionVMs.Remove(this.SelectedCollection);
        }

        private RelayCommand addCardCommand;
        public RelayCommand AddCardCommand
        {
            get { return addCardCommand ?? (addCardCommand = new RelayCommand(AddCardExecute)); }
        }

        private void AddCardExecute()
        {
            var card = new Cardinstance(LibraryVM.SelectedCard, Faces[4], States[0]);
            this.SelectedCollection.Cardinstances.Add(card);
            
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.Collections.Update(SelectedCollection);
                db.SaveChanges();
            }

            this.SelectedCollection.Amount++;
        }

        private RelayCommand deleteCardCommand;
        public RelayCommand DeleteCardCommand
        {
            get { return deleteCardCommand ?? (deleteCardCommand = new RelayCommand(DeleteCardExecute)); }
        }

        private void DeleteCardExecute()
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                db.Cardinstances.Remove(SelectedCollection.SelectedCardInstance);
                db.SaveChanges();
            }

            SelectedCollection.Cardinstances.Remove(SelectedCollection.SelectedCardInstance);
            this.SelectedCollection.Amount--;
        }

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
        #endregion

        private RelayCommand sortCommand;
        public RelayCommand SortCommand
        {
            get { return sortCommand ?? (sortCommand = new RelayCommand(SortExecute)); }
        }

        private void SortExecute()
        {
            collectionsView.SortDescriptions.Clear();
            if (Rad1)
                collectionsView.SortDescriptions.Add(new SortDescription("Amount", ListSortDirection.Ascending));
            if (Rad2)
                collectionsView.SortDescriptions.Add(new SortDescription("Amount", ListSortDirection.Descending));
            if (Rad3)
                collectionsView.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
        }

        private RelayCommand filterCommand;
        public RelayCommand FilterCommand
        {
            get { return filterCommand ?? (filterCommand = new RelayCommand(FilterExecute)); }
        }

        private void FilterExecute()
        {
            //Зачем?
        }

        private RelayCommand resetFiltersCommand;
        public RelayCommand ResetFiltersCommand
        {
            get { return resetFiltersCommand ?? (resetFiltersCommand = new RelayCommand(ResetFiltersExecute)); }
        }

        private void ResetFiltersExecute()
        {
            collectionsView.SortDescriptions.Clear();
            collectionsView.Filter = i => true;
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
                CollectionsView.Filter = c =>
                {
                    Collection? collection = c as Collection;
                    if (collection.Name.ToLower().Contains(Search.ToLower()) ||
                        collection.CollectionType.ToLower().Contains(Search.ToLower()))
                        return true;
                    return false;
                };
            }
        }

        #endregion
    }
}
