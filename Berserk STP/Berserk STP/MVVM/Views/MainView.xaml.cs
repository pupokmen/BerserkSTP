using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Berserk_STP.MVVM.Views
{
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();
        }

        private void CollectionTab_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            База_карт.Visibility = Visibility.Collapsed;
            Коллекция.Visibility = Visibility.Visible;
            Сущности.Visibility = Visibility.Collapsed;
        }

        private void CardTab_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            База_карт.Visibility = Visibility.Visible;
            Коллекция.Visibility = Visibility.Collapsed;
            Сущности.Visibility = Visibility.Collapsed;
        }

        private void InstancesTab_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            База_карт.Visibility = Visibility.Collapsed;
            Коллекция.Visibility = Visibility.Collapsed;
            Сущности.Visibility = Visibility.Visible;
        }

        private void LibraryButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(Stack1))
            {
                if (child is RadioButton radioButton)
                {
                    radioButton.IsChecked = false;
                }
            }

            CardsSearch.Text = "";
        }

        private void CollectionButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(Stack2))
            {
                if (child is RadioButton radioButton)
                {
                    radioButton.IsChecked = false;
                }
            }
            CollectionsSearch.Text = "";
        }

        private void InstanceButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var child in LogicalTreeHelper.GetChildren(Stack3))
            {
                if (child is RadioButton radioButton)
                {
                    radioButton.IsChecked = false;
                }
            }
            InstancesSearch.Text = "";
        }
    }
}