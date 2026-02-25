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
    /// Логика взаимодействия для AlbumsPage.xaml
    /// </summary>
    public partial class AlbumsPage : Page
    {
        public AlbumsPage()
        {
            InitializeComponent();
            LoadAlbums();
        }

        private void LoadAlbums()
        {
            var albums = Class1.connect.Albums
                        .Include("Artists")
                        .ToList();
            AlbumsGrid.ItemsSource = albums;
        }
    }
}
