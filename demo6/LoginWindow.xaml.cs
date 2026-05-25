using demo6.Helpers;
using demo6.Models;
using demo6.Pages;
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

namespace demo6
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void OnAuth(object sender, RoutedEventArgs e)
        {
            User? user = DbControl.AuthorizeUser(LoginBox.Text, PasswordBox.Password);

            if (user != null)
            {
                new MainWindow(user).Show();
                Close();
            }
            else
            {
                ErrorBlock.Text = "Неверный логин или пароль";
                ErrorBlock.Visibility = Visibility.Visible;
                PasswordBox.Password = "";
            }
        }

        private void OnGuest(object sender, RoutedEventArgs e)
        {
            new MainWindow(null).Show();
            Close();
        }
    }
}
