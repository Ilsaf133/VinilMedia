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

namespace VinilMedia.Views
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
         
            LoginError.Text = "";
            FullNameError.Text = "";
            PasswordError.Text = "";
            ConfirmError.Text = "";

            string login = LoginBox.Text.Trim();
            string fullName = FullNameBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = ConfirmBox.Password;

            bool isValid = true;

            
            if (string.IsNullOrEmpty(login))
            {
                LoginError.Text = "Введите email.";
                isValid = false;
            }
            else if (!IsValidEmail(login))
            {
                LoginError.Text = "Некорректный email.";
                isValid = false;
            }
            else
            {
                
                if (Class1.connect.Users.Any(u => u.Login == login))
                {
                    LoginError.Text = "Пользователь с таким email уже существует.";
                    isValid = false;
                }
            }

          
            if (string.IsNullOrEmpty(fullName))
            {
                FullNameError.Text = "Введите полное имя.";
                isValid = false;
            }

          
            if (string.IsNullOrEmpty(password))
            {
                PasswordError.Text = "Введите пароль.";
                isValid = false;
            }
            else if (!IsPasswordValid(password))
            {
                PasswordError.Text = "Пароль должен содержать хотя бы одну цифру, одну букву и один из символов !@#?$.";
                isValid = false;
            }

           
            if (password != confirm)
            {
                ConfirmError.Text = "Пароли не совпадают.";
                isValid = false;
            }

            if (!isValid)
                return;

           
            var newUser = new Users
            {
                Login = login,
                Password_hash = password, 
                Full_name = fullName,
                ID_role = 1 
            };

            Class1.connect.Users.Add(newUser);
            Class1.connect.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

      
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        
        private bool IsPasswordValid(string password)
        {
            bool hasDigit = password.Any(char.IsDigit);
            bool hasLetter = password.Any(char.IsLetter);
            bool hasSpecial = password.Any(c => "!@#?$".Contains(c));
            return hasDigit && hasLetter && hasSpecial;
        }
    }
}
