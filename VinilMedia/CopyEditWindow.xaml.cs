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
    /// Логика взаимодействия для CopyEditWindow.xaml
    /// </summary>
    public partial class CopyEditWindow : Window
    {
        private Copies _currentCopy;
        private bool _isNew;

        public CopyEditWindow() 
        {
            InitializeComponent();
            _currentCopy = new Copies();
            _isNew = true;
            LoadAlbums();
            DataContext = _currentCopy;
        }

        public CopyEditWindow(Copies copy) 
        {
            InitializeComponent();
            _currentCopy = copy;
            _isNew = false;
            LoadAlbums();
            DataContext = _currentCopy;

            
            AlbumCombo.SelectedValue = copy.ID_album;
            ConditionCombo.Text = copy.Condition;
            PriceBox.Text = copy.Purchase_price?.ToString();
            DatePicker.SelectedDate = copy.Purchase_date;
            StatusCombo.Text = copy.Status;
            NotesBox.Text = copy.Notes;
        }

        private void LoadAlbums()
        {
            var albums = Class1.connect.Albums.ToList();
            AlbumCombo.ItemsSource = albums;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            
            if (AlbumCombo.SelectedValue == null)
            {
                MessageBox.Show("Выберите альбом.");
                return;
            }
            if (string.IsNullOrWhiteSpace(ConditionCombo.Text))
            {
                MessageBox.Show("Выберите состояние.");
                return;
            }

            _currentCopy.ID_album = (int)AlbumCombo.SelectedValue;
            _currentCopy.ID_owner = Class1.CurrentUser.ID_user; 
            _currentCopy.Condition = ConditionCombo.Text;
            if (decimal.TryParse(PriceBox.Text, out decimal price))
                _currentCopy.Purchase_price = price;
            else
                _currentCopy.Purchase_price = null;

            _currentCopy.Purchase_date = DatePicker.SelectedDate;
            _currentCopy.Status = StatusCombo.Text;
            _currentCopy.Notes = NotesBox.Text;

            if (_isNew)
            {
                Class1.connect.Copies.Add(_currentCopy);
            }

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
