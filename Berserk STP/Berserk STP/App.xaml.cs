using Berserk_STP.MVVM.Models;
using Berserk_STP.MVVM.ViewModels;
using Berserk_STP.MVVM.Views;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using Berserk_STP.ScaffoldModels;
using System.Windows.Data;
using System;
using System.Collections.Generic;

namespace Berserk_STP
{
    public partial class App : Application
    {
        MainViewModel mainViewModel = new MainViewModel();
        protected override void OnStartup(StartupEventArgs e)
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                var cards = db.Cards
                    .Include(c => c.Set)
                    .Include(c => c.Rarity)
                    .ToList();
                foreach (var card in cards)
                {
                    mainViewModel.LibraryVM.CardVMs.Add(card);
                }

                var collections = db.Collections
                    .Include(c => c.Cardinstances)
                        .ThenInclude(i => i.IdCardNavigation)
                    .Include(c => c.Cardinstances)
                        .ThenInclude(i => i.IdStateNavigation)
                    .ToList();

                var states = db.States
                    .ToList();
                foreach (var state in states)
                {
                    mainViewModel.States.Add(state);
                }

                var faces = db.Faces
                    .Include(f => f.Cardinstances)
                    .ToList();

                foreach (var face in faces)
                {
                    mainViewModel.Faces.Add(face);
                }

                foreach (var coll in collections)
                {
                    coll.CollectionView = CollectionViewSource.GetDefaultView(coll.Cardinstances);
                    mainViewModel.CollectionVMs.Add(coll);
                }

            }

            var window = new MainView();
            window.DataContext = mainViewModel;
            this.MainWindow = window;
            window.Show();
        }


        protected override void OnExit(ExitEventArgs e)
        {
            using (ScaffoldApplicationContext db = new ScaffoldApplicationContext())
            {
                UpdateStates(db);
                UpdateFaces(db);

                //foreach (var coll in mainViewModel.CollectionVMs)
                //    foreach (var card in coll.Cardinstances)
                //        db.Cardinstances.Update(card);

                db.Collections.UpdateRange(mainViewModel.CollectionVMs);
                
                db.SaveChanges();
            }

            base.OnExit(e);
        }

        public void UpdateFaces(ScaffoldApplicationContext db)
        {
            List<Cardinstance> cards = new List<Cardinstance>();
            foreach (var coll in mainViewModel.CollectionVMs)
            {
                cards.AddRange(coll.Cardinstances);
            }

            foreach (var face in mainViewModel.Faces)
            {
                var cardinstances = from i in cards
                                    where i.IdFaceNavigation == face
                                    select i;

                face.Cardinstances.Clear();

                foreach (var item in cardinstances)
                {
                    face.Cardinstances.Add(item);
                }
            }

            db.Faces.UpdateRange(mainViewModel.Faces);
        }

        public void UpdateStates(ScaffoldApplicationContext db)
        {
            List<Cardinstance> cards = new List<Cardinstance>();
            foreach (var coll in mainViewModel.CollectionVMs)
            {
                cards.AddRange(coll.Cardinstances);
            }

            foreach (var state in mainViewModel.States)
            {
                var cardinstances = from i in cards
                                    where i.IdStateNavigation == state
                                    select i;

                state.Cardinstances.Clear();

                foreach (var item in cardinstances)
                {
                    state.Cardinstances.Add(item);
                }
            }

            db.States.UpdateRange(mainViewModel.States);
        }
    }
}
