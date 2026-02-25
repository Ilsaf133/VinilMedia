using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VinilMedia.BD;
using System.Data.Entity;

namespace VinilMedia.Views
{
    /// <summary>
    /// Логика взаимодействия для MyCopiesPage.xaml
    /// </summary>
    public partial class MyCopiesPage : Page
    {
        public MyCopiesPage()
        {
            InitializeComponent();
            LoadCopies();
        }

        private void LoadCopies()
        {
            var copies = Class1.connect.Copies
                        .Where(c => c.ID_owner == Class1.CurrentUser.ID_user)
                        .Include("Albums")
                        .ToList();
            CopiesGrid.ItemsSource = copies;
        }

       
        private void AddCopy_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CopyEditWindow(); 
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
                LoadCopies();
        }

       
        private void EditCopy_Click(object sender, RoutedEventArgs e)
        {
            if (CopiesGrid.SelectedItem is Copies selectedCopy)
            {
                var dialog = new CopyEditWindow(selectedCopy);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                    LoadCopies();
            }
            else
            {
                MessageBox.Show("Выберите копию для редактирования.", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        
        private void DeleteCopy_Click(object sender, RoutedEventArgs e)
        {
            if (CopiesGrid.SelectedItem is Copies selectedCopy)
            {
                var result = MessageBox.Show("Удалить эту копию?", "Подтверждение",
                                             MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    Class1.connect.Copies.Remove(selectedCopy);
                    Class1.connect.SaveChanges();
                    LoadCopies();
                }
            }
            else
            {
                MessageBox.Show("Выберите копию для удаления.", "Информация",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
