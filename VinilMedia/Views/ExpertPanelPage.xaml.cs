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

namespace VinilMedia.Views
{
    /// <summary>
    /// Логика взаимодействия для ExpertPanelPage.xaml
    /// </summary>
    public partial class ExpertPanelPage : Page
    {
        public ExpertPanelPage()
        {
            InitializeComponent();
            LoadAlbums();
        }

        private void LoadAlbums()
        {
            var albums = Class1.connect.Albums
                        .Include("Artists")
                        .Where(a => a.Verified_by == null) 
                        .ToList();
            AlbumsGrid.ItemsSource = albums;
        }

        private void AlbumsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AlbumsGrid.SelectedItem is Albums album)
            {
                RarityCombo.Text = album.Rarity;
            }
        }

        private void Verify_Click(object sender, RoutedEventArgs e)
        {
            if (AlbumsGrid.SelectedItem is Albums album)
            {
                album.Rarity = RarityCombo.Text;
                album.Verified_by = Class1.CurrentUser.ID_user;
                album.Verified_date = DateTime.Today;
                Class1.connect.SaveChanges();
                LoadAlbums();
                MessageBox.Show("Редкость подтверждена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите альбом.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
