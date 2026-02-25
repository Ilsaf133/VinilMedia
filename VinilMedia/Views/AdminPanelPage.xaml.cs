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
    /// Логика взаимодействия для AdminPanelPage.xaml
    /// </summary>
    public partial class AdminPanelPage : Page
    {
        public AdminPanelPage()
        {
            InitializeComponent();
            LoadArtists();
            LoadAlbums();
        }

        private void LoadArtists()
        {
            ArtistsGrid.ItemsSource = Class1.connect.Artists.ToList();
        }

        private void LoadAlbums()
        {
            var albums = Class1.connect.Albums
                        .Include("Artists")
                        .ToList();
            AlbumsGrid.ItemsSource = albums;
        }

        
        private void AddArtist_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ArtistEditWindow();
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
                LoadArtists();
        }

        private void EditArtist_Click(object sender, RoutedEventArgs e)
        {
            if (ArtistsGrid.SelectedItem is Artists artist)
            {
                var dialog = new ArtistEditWindow(artist);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                    LoadArtists();
            }
            else
                MessageBox.Show("Выберите исполнителя.");
        }

        private void DeleteArtist_Click(object sender, RoutedEventArgs e)
        {
            if (ArtistsGrid.SelectedItem is Artists artist)
            {
                if (MessageBox.Show("Удалить исполнителя? Это может затронуть связанные альбомы.", "Подтверждение",
                                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                   Class1.connect.Artists.Remove(artist);
                    Class1.connect.SaveChanges();
                    LoadArtists();
                }
            }
        }

        
        private void AddAlbum_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AlbumEditWindow();
            dialog.Owner = Window.GetWindow(this);
            if (dialog.ShowDialog() == true)
                LoadAlbums();
        }

        private void EditAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (AlbumsGrid.SelectedItem is Albums album)
            {
                var dialog = new AlbumEditWindow(album);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                    LoadAlbums();
            }
            else
                MessageBox.Show("Выберите альбом.");
        }

        private void DeleteAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (AlbumsGrid.SelectedItem is Albums album)
            {
                if (MessageBox.Show("Удалить альбом? Все связанные копии также будут удалены.", "Подтверждение",
                                    MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    Class1.connect.Albums.Remove(album);
                    Class1.connect.SaveChanges();
                    LoadAlbums();
                }
            }
        }
    }
}
