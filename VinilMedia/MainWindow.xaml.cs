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

namespace VinilMedia
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UserInfoText.Text = $"Пользователь: {Class1.CurrentUser.Full_name} ({Class1.CurrentUser.Roles.Name_role})";

            switch (Class1.CurrentUser.ID_role)
            {
                case 1: 
                    BtnMyCopies.Visibility = Visibility.Visible;
                    break;
                case 2: 
                    BtnExpert.Visibility = Visibility.Visible;
                    break;
                case 3:
                    BtnAdmin.Visibility = Visibility.Visible;
                    break;
            }

           
            ShowAlbums_Click(null, null);
        }

        private void ShowAlbums_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.AlbumsPage());
        }

        private void ShowMyCopies_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.MyCopiesPage());
        }

        private void ShowExpertPanel_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.ExpertPanelPage());
        }

        private void ShowAdminPanel_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Views.AdminPanelPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}
