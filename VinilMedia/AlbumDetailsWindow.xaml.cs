using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для AlbumDetailsWindow.xaml
    /// </summary>
    public partial class AlbumDetailsWindow : Window
    {
        private int _albumId;

        public AlbumDetailsWindow(int albumId)
        {
            InitializeComponent();
            _albumId = albumId;
            LoadAlbumInfo();
            LoadCopies();
        }

        private void LoadAlbumInfo()
        {
           
            var album = Class1.connect.Albums
                        .Include("Artists")
                        .FirstOrDefault(a => a.ID_album == _albumId);

            if (album != null)
            {
                AlbumTitle.Text = album.Title_album;
                
                ArtistName.Text = album.Artists?.Name_artist ?? "Неизвестный исполнитель";
            }
        }

        private void LoadCopies()
        {
           
            var copies = Class1.connect.Copies
                        .Where(c => c.ID_album == _albumId)
                        .Include("Users")       
                        .ToList();
            CopiesGrid.ItemsSource = copies;
        }
    }
}
