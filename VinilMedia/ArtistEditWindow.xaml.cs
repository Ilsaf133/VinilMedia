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
    /// Логика взаимодействия для ArtistEditWindow.xaml
    /// </summary>
    public partial class ArtistEditWindow : Window
    {
        private Artists _artist;
        private bool _isNew;

        public ArtistEditWindow()
        {
            InitializeComponent();
            _artist = new Artists();
            _isNew = true;
            DataContext = _artist;
        }

        public ArtistEditWindow(Artists artist)
        {
            InitializeComponent();
            _artist = artist;
            _isNew = false;
            NameBox.Text = artist.Name_artist;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите имя исполнителя.");
                return;
            }

            _artist.Name_artist = NameBox.Text;

            if (_isNew)
                Class1.connect.Artists.Add(_artist);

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
