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
using System.Windows.Shapes;
using VinilMedia.BD;

namespace VinilMedia
{
    /// <summary>
    /// Логика взаимодействия для AlbumEditWindow.xaml
    /// </summary>
    public partial class AlbumEditWindow : Window
    {
        private Albums _album;
        private bool _isNew;

        public AlbumEditWindow()
        {
            InitializeComponent();
            _album = new Albums();
            _isNew = true;
            LoadArtists();
            DataContext = _album;
        }

        public AlbumEditWindow(Albums album)
        {
            InitializeComponent();
            _album = album;
            _isNew = false;
            LoadArtists();
            TitleBox.Text = album.Title_album;
            ArtistCombo.SelectedValue = album.ID_artist;
            YearBox.Text = album.Release_year?.ToString();
            GenreBox.Text = album.Genre;
            RarityCombo.Text = album.Rarity;
        }

        private void LoadArtists()
        {
            ArtistCombo.ItemsSource = Class1.connect.Artists.ToList();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название альбома.");
                return;
            }
            if (ArtistCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите исполнителя.");
                return;
            }

            _album.Title_album = TitleBox.Text;
            _album.ID_artist = (int)ArtistCombo.SelectedValue;
            if (int.TryParse(YearBox.Text, out int year))
                _album.Release_year = year;
            else
                _album.Release_year = null;
            _album.Genre = GenreBox.Text;
            _album.Rarity = RarityCombo.Text;

            if (_isNew)
                Class1.connect.Albums.Add(_album);

            Class1.connect.SaveChanges();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

